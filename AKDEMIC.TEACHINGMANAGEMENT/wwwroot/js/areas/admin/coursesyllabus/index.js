var index = function () {

    var datatable = {
        object : null,
        options: {
            ajax: {
                url: `/admin/curso-silabo/get`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    delete data.columns;
                    data.termId = $(".select2-terms").val();
                    data.careerId = $(".select2-areacareers").val();
                    data.curriculumId = $(".select2-plans").val(); 
                    data.academicProgramId = $(".select2-tprograms").val();
                    data.cycle = $(".select2-cyccles").val();
                    data.searchValue = $("#search").val();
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
                    data: "career",
                    title: "Escuela Profesional"
                },
                {
                    data: "academicProgram",
                    title: "Programa de Estudios"
                },
                {
                    data: "cycle",
                    title: "Ciclo",
                    width: 50
                },
                {
                    data: null,
                    title: "Opciones",
                    width: 200,
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        //if (row.canEdit) {
                            tmp += `<a href='/admin/curso-silabo/curso/${row.courseId}/periodo/${row.termId}/plan/${row.curriculumId}/silabo' class='btn btn-brand btn-sm m-btn m-btn--icon' title="Sílabo"><span><i class="la la-cog"></i><span>Ver Silabo</span></span></a>`;
                        //} 
                        return tmp;
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#ajax_data").DataTable(datatable.options);
        }
    }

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


                //$(".select2-areacareers").empty();
                //$.ajax({
                //    url: `/carreras/get`
                //}).done(function (result) {
                //    result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                //    $(".select2-areacareers").select2({
                //        //minimumResultsForSearch: -1,
                //        data: result.items
                //    });

                $(".select2-areacareers").on("change", function () {

                    var id = $(this).val();

                    if (id === _app.constants.guid.empty) {
                        select.plans.empty();
                        select.programs.empty();
                        select.cicles.empty();
                    } else {
                        select.cicles.empty();
                        select.plans.empty();
                        select.programs.load($(this).val());
                    }
                });

                //    $(".select2-areacareers").trigger("change");
                //});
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
                    url: `/planes-estudio/${programId}/programas-academicos/get`.proto().parseURL()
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
                        select.plans.empty();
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

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        onButtonSearch: function () {
            $(".btn-will-search").click(function () {
                if (datatable.object === null) {
                    datatable.init();
                } else {
                    datatable.reload();
                }
            });
        },
        init: function () {
            this.onSearch();
            this.onButtonSearch();
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});