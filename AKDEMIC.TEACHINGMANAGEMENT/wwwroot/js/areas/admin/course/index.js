var CourseTable = function () {
    var courseDatatable = null;
    var courseDatatableinit=false;
    var options = {
        ajax: {
            url: `/admin/cursos/get`.proto().parseURL(),
            type: "GET",
            dataType: "JSON",
            data: function (data) {
                delete data.columns;
                data.tid=$(".select2-terms").val();
                data.acid=$(".select2-areacareers").val();
                data.pid=$(".select2-plans").val();
                data.proid=$(".select2-tprograms").val();
                data.cycid=$(".select2-cyccles").val();
                data.search = $("#search").val();
            }
        },
        columns: [
            {
                data: "code",
                title: "Código",
                width: 80
            },
            {
                data: "name",
                title: "Curso"
            },
            {
                data: "area",
                title: "Área Curricular"
            },
            {
                data: "program",
                title: "Programa de Estudios"
            },
            {
                data: "cycle",
                title: "Ciclo",
                width: 50
            },
            {
                data: "type",
                title: "Condición"
            },
            {
                data: null,
                title: "Opciones",
                width: 200,
                orderable: false,
                render: function (row) {
                    var tmp = "";
                    if (row.canEdit) {
                        tmp += `<a href='/admin/cursos/${row.id}/periodo/${$(".select2-terms").val()}' class='btn btn-brand btn-sm m-btn m-btn--icon' title="Sílabo"><span><i class="la la-cog"></i><span>Gestionar</span></span></a>`;
                    } else {
                        if (row.hasSylabus) {
                            tmp += `<button data-id="${row.id}" data-code="${row.code}" data-name="${row.name}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-watch-detail" title="Sílabo"><span><i class="la la-cog"></i><span>Ver</span></span></button>`;
                        }
                    }
                    return tmp;
                }
            }
        ]
    };

    var events = {
        init: function () {
            $("body").on("click", ".btn-edit", function () {
                var aux = $(this);
                var id = aux.data("id");
                location.href = `/admin/cursos/${id}/periodo/${$(".select2-terms").val()}`.proto().parseURL();
            });

            $("body").on("click", ".btn-watch-detail", function () {
                var cid = $(this).data("id");
                var code = $(this).data("code");
                var name = $(this).data("name");
                var pid = $(".select2-terms").val();
                var courseinfo = code + "-" + name;
                $("#modal-course-term-detail-label").html("Detalle del Curso " + courseinfo);
                $("#tabContent a").first().addClass("active").addClass("show");
                $("#general").addClass("active").addClass("show");
                $("#course_term_detail_modal").modal("toggle");
                $("#course_term_detail_modal").one("shown.bs.modal", function (e) {
                    mApp.block("#course_term_detail_modal .modal-content", { type: "loader", message: "Cargando..." });
                    $.ajax({
                        url: `/admin/cursos/${cid}/periodo/${pid}/get`.proto().parseURL()
                    }).done(function (data) {
                        var formElements = $("#course-term-detail-form").get(0).elements;
                        formElements["DetailCourseId"].value = cid;
                        formElements["DetailTermId"].value = pid;
                        formElements["DetailCourse"].value = data.course;
                        formElements["DetailTerm"].value = data.term;
                        formElements["DetailWeekHours"].value = data.weekhours;
                        formElements["DetailCredits"].value = data.credits;
                        $("#modal-course-term-detail-label").html("Detalle del Curso " + courseinfo + "&emsp;|&emsp;Periodo " + data.term);
                        evaluationOptions.ajax.url = "/admin/cursos/" + cid + "/periodo/" + pid + "/evaluaciones/get/v2";
                        sectionOptions.ajax.url = "/admin/cursos/" + cid + "/periodo/" + pid + "/secciones/get/all";
                        datatableDetailEvaluation = $(".m-datatable-evaluations").DataTable(evaluationOptions);
                        datatableDetailSection = $(".m-datatable-sections").DataTable(sectionOptions);
                        mApp.unblock("#course_term_detail_modal .modal-content");
                    });
                });
                $("#course_term_detail_modal").one("hidden.bs.modal", function (e) {
                    datatableDetailEvaluation.destroy();
                    datatableDetailSection.destroy();
                    var formElements = $("#course-term-detail-form").get(0).elements;
                    formElements["DetailCourse"].value = null;
                    formElements["DetailCourseId"].value = null;
                    formElements["DetailTerm"].value = null;
                    formElements["DetailTermId"].value = null;
                    formElements["DetailWeekHours"].value = null;
                    formElements["DetailCredits"].value = null;
                    $("#tabContent a").removeClass("active").removeClass("show");
                    $(".tab-pane").removeClass("active").removeClass("show");
                });
            });
        }
    };

    var evaluationOptions = {
        bPaginate: false,
        bLengthChange: false,
        bFilter: true,
        bInfo: false,
        ajax: {
            url: "",
            method: 'GET',
            dataSrc: ""
        },
        columns: [
            {
                data: "name",
                title: "Nombre",
            },
            {
                data: "percentage",
                title: "Porcentaje (%)",
                template: "{{percentage}} %",
                textAlign: "center"
            },
            {
                data: null,
                title: "Recuperable",
                textAlign: "center",
                render: function (row) {
                    var status = {
                        1: { "title": "Recuperable", "class": " m-badge--success" },
                        2: { "title": "No Recuperable", "class": " m-badge--danger" }
                    };
                    var index = row.retrievable ? 1 : 2;
                    return "<span class='m-badge " + status[index].class + " m-badge--wide'>" + status[index].title + "</span>";
                }
            }
        ]
    };

    var subTableSchedulesInit = function (e) {
        var cid = $("#DetailCourseId").val();
        var pid = $("#DetailTermId").val();

        $("<div/>").attr("id", "child_data_schedule_" + e.data.id).appendTo(e.detailCell).mDatatable({
            data: {
                type: "remote",
                source: {
                    read: {
                        url: "/admin/cursos/" + cid + "/periodo/" + pid + "/secciones/" + e.data.id + "/horariosclase/get"
                    },
                },
                pageSize: 10,
                saveState: {
                    cookie: true,
                    webstorage: true
                }
            },

            // layout definition
            layout: {
                theme: "default",
                class: "",
                scroll: true,
                height: 300,
                footer: false,

            },

            sortable: true,
            pagination: true,
            toolbar: {
                // toolbar items
                items: {
                    // pagination
                    pagination: {
                        // page size select
                        pageSizeSelect: [10, 20, 30, 50, 100],
                    },
                    info: false
                },
            },
            // columns definition
            columns: [
                {
                    field: "weekday",
                    title: "Día",
                    width: 70,
                },
                {
                    field: "time",
                    title: "Horario",
                    template: function (row) {
                        var hour = Math.floor(row.duration);
                        var minutes = row.duration % 1;
                        return "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + minutes * 60 + "m)"));
                    },
                    width: 120,
                },
                {
                    field: "teacher",
                    title: "Docentes",
                    width: 250,
                    responsive: {
                        visible: "md",
                        hidden: "sm"
                    },
                    template: function (row) {
                        var tmp = "";
                        if (row.teacher) {
                            row.teacher.split("\r\n").forEach(function (item) {
                                tmp += item + "<br/>";
                            });
                        }
                        return tmp;
                    }
                },
                {
                    field: "classroom",
                    title: "Aula",
                    width: 40,
                    textAlign: "center"
                }
            ]
        });
    };

    var sectionOptions = {
        bPaginate: false,
        bLengthChange: false,
        bFilter: true,
        bInfo: false,
        ajax: {
            url: "",
            method: 'GET',
            dataSrc: ""
        },
        columns: [
            {
                data: "code",
                title: "Código",
                width: 80
            },
            {
                data: "teacher",
                title: "Docente",
                width: 300
            },
            {
                data: "vacancies",
                title: "Max. Vacantes",
                width: 150,
                textAlign: "center"
            }
        ]
    };

    var select = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.plans.init();
            this.programs.init();
            this.cicles.init();
        },
        terms: {
            init: function () {
                $(".select2-terms").select2();
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items
                    });

                    if (result.selected) {
                        $(".select2-terms").val(result.selected).trigger("change");
                    }
                });

                //$(".select2-terms").on("change", function () {
                //    var value = $(this).val();
                //    var url = $("#btn_modalities").attr("href");
                //    var newUrl = updateURLParameter(url, "termId", value);
                //    $("#btn_modalities").attr("href", newUrl);
                //});
            }
        },
        careers: {
            init: function () {

                $(".select2-areacareers").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });


                $(".select2-areacareers").on("change", function () {

                    var id = $(this).val();

                    if (id === _app.constants.guid.empty) {
                        select.plans.empty();
                        select.programs.empty();
                        select.cicles.empty();
                    } else {
                        select.cicles.empty();
                        //select.plans.empty();
                        select.plans.load2($(this).val());
                        select.programs.load($(this).val());
                    }
                });
                   

            }
        },
        plans: {
            init: function () {
                $(".select2-plans").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un plan",
                    disabled: true
                });

                $(".select2-plans").on("change", function () {
                    var id = $(this).val();

                    if (id === _app.constants.guid.empty) {
                        //select.programs.empty();
                        select.cicles.empty();
                    } else {
                        //select.programs.load($(this).val());
                        select.cicles.load($(this).val());
                    }
                });
            },
            load: function (programId) {
                $(".select2-plans").empty();
                $.ajax({
                    url: `/planes-estudio/${programId}/programas-academicos/get?onlyActive=true`.proto().parseURL()
                    //url: `/planes2?careerId=${careerId}`.proto().parseURL()
                }).done(function (data) {

                    //data.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-plans").select2({
                        minimumResultsForSearch: -1,
                        data: data,
                        disabled: false
                    }).trigger("change");

                });
            },
            load2: function (careerId) {
                $(".select2-plans").empty();

                $.ajax({
                    url: `/planes2?careerId=${careerId}&onlyActive=true`.proto().parseURL()
                    //url: `/planes2?careerId=${careerId}`.proto().parseURL()
                }).done(function (data) {

                    data.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-plans").select2({
                        minimumResultsForSearch: -1,
                        data: data,
                        disabled: false
                    }).trigger("change");

                });
            },
            empty: function () {
                $(".select2-plans").empty();
                $(".select2-plans").select2({
                    placeholder: "Seleccione un plan",
                    disabled: true
                });
            }
        },
        programs: {
            init: function () {
                $(".select2-tprograms").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un programa",
                    disabled: true
                });
                $(".select2-tprograms").on("change", function () {
                    var id = $(this).val();

                    if (id === _app.constants.guid.empty) {
                        select.plans.load2($(".select2-areacareers").val());
                        select.cicles.empty();
                    } else {
                        select.plans.load($(this).val());
                        select.cicles.load($(this).val());
                    }
                });
            },
            load: function (careerId) {
                //plans
                $(".select2-tprograms").empty();
                $(".select2-tprograms").prop("disabled", true);
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                    //url: `/programas-por-plan?planId=${planId}`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-tprograms").select2({
                        minimumResultsForSearch: -1,
                        data: data.items,
                        disabled: false
                    }).trigger("change");
                });
            },
            empty: function () {
                $(".select2-tprograms").empty();
                $(".select2-tprograms").select2({
                    placeholder: "Seleccione un programa",
                    disabled: true
                });
            }
        },
        cicles: {
            init: function () {
                $(".select2-cyccles").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un ciclo",
                    disabled: true
                });
            },
            load: function (planId) {
                $(".select2-cyccles").empty();
                $.ajax({
                    url: `/planes-estudio/${planId}/niveles/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-cyccles").select2({
                        minimumResultsForSearch: -1,
                        data: data.items,
                        disabled: false
                    });
                });
            },
            empty: function () {
                $(".select2-cyccles").empty();
                $(".select2-cyccles").select2({
                    placeholder: "Seleccione un ciclo",
                    disabled: true
                });
            }
        }
    };

    var datatable = {
        init: function () {
            courseDatatable = $("#ajax_data").DataTable(options);
        }
    }

    var itext = {
        init: function () {

            $(".btn-will-search").click(function () {
                if(!courseDatatableinit){
                    datatable.init();
                    courseDatatableinit=true;
                }else  {
                    courseDatatable.ajax.reload();
                }
            });

            events.init();
            //var timer = 0;
            //$("#search").doneTyping(function () {
            //   courseDatatable.ajax.reload();
            //});
            //$("#search").keyup(function () {
            //    clearTimeout(timer);

            //    timer = setTimeout(function () {
            //        datatable.courses.reload();
            //    }, 500);
            //});
        }
    }

    function updateURLParameter(url, param, paramVal) {
        var newAdditionalURL = "";
        var tempArray = url.split("?");
        var baseURL = tempArray[0];
        var additionalURL = tempArray[1];
        var temp = "";
        if (additionalURL) {
            tempArray = additionalURL.split("&");
            for (var i = 0; i < tempArray.length; i++) {
                if (tempArray[i].split('=')[0] != param) {
                    newAdditionalURL += temp + tempArray[i];
                    temp = "&";
                }
            }
        }

        var rows_txt = temp + "" + param + "=" + paramVal;
        return baseURL + "?" + newAdditionalURL + rows_txt;
    }
    return {
        init: function () {
            select.init();
            itext.init();
        }
    }
}();

$(function () {
    CourseTable.init();
});