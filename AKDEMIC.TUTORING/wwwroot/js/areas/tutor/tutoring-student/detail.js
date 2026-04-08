var InitApp = function () {

    var studentid = $("#Id").val();
    var termId = $("#CurrentTermId").val();

    var events = {
        return: {
            load: function () {
                $(".m-content").on("click", ".index-return", function () {
                    $("#option-block").removeClass("m--hide");
                    $("#information-block").addClass("m--hide");
                    $("#information-block").html("");
                    pages.clear();
                    //mApp.block("#information-block");

                    //$.ajax({
                    //    url: (`/academico/alumnos/informacion/opciones`).proto().parseURL()
                    //}).done(function (data) {
                    //    pages.clear();

                    //    $("#information-block").html(data);

                    //    events.options.load();
                    //}).fail(function () {
                    //    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    //}).always(function () {
                    //    mApp.unblock("#information-block");
                    //});
                })
            }
        },
        options: {
            load: function () {
                $(".general-data").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/datos-generales`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);

                        events.information.load();
                        pages.general.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });
                $(".curriculum-progress").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/situacion-academica`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.curriculumprogress.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });
                $(".student-situation").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/estudiante/situacion`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.studentSituation.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });
                $(".schedule").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/horario`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.schedule.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });

                if ($('#IsBachelor').val() == 0) {
                    $("#modal-documents .notBachelor").hide();
                }

                $(".student-sections").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/matriculas`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.studentSections.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });

                $(".student-reports").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/reportes?termId=${termId}`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.reports.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });

                $(".student-problems").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/problemas`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.problems.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });

                $(".student-sessions").on("click", function () {
                    $("#option-block").addClass("m--hide");
                    $("#information-block").removeClass("m--hide");

                    mApp.block("#information-block");

                    $.ajax({
                        url: (`/tutor/tutorados/detalle/${studentid}/sesiones`).proto().parseURL()
                    }).done(function (data) {
                        $("#information-block").html(data);
                        events.return.load();
                        pages.sessions.init();
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#information-block");
                    });
                });
            }
        },
        information: {
            load: function () {
                events.return.load();
            }
        },
        password: {
            load: function () {
                events.return.load();
            }
        },
        procedures: {
            load: function () {
                events.return.load();
            }
        },
        init: function () {
            events.options.load();
        }
    };

    var pages = {
        general: {
            form: {
                object: null,
                init: function () {
                    this.object = $("#edit-form").validate({
                        messages: {
                            Name: {
                                pattern: "Por favor el apellido solo debe contener letras."
                            },
                            PaternalSurname: {
                                pattern: "Por favor el apellido solo debe contener letras."
                            },
                            MaternalSurname: {
                                pattern: "Por favor el apellido solo debe contener letras."
                            },
                            PhoneNumber: {
                                pattern: "El campo no tiene el formato correcto (Ejemplo: 989419189 o 3255564 )"
                            },
                            Dni: {
                                pattern: "Por favor el Dni solo debe contener números.",
                                maxlength: "Por favor el Dni solo debe 8 contener dígitos.",
                                minlength: "Por favor el Dni debe 8 contener dígitos.",
                            }
                        },
                        submitHandler: function (form) {

                            var formData = new FormData($(form)[0]);

                            mApp.block("#information-block");

                            $.ajax({
                                url: $(form).attr("action"),
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                                    $("#student-picture").attr("src", $("#current-picture").attr("src"));

                                    var fullname = $("#MaternalSurname").val() !== "" ?
                                        $("#PaternalSurname").val() + " " + $("#MaternalSurname").val() + ", " + $("#Name")
                                        : $("#PaternalSurname").val() + ", " + $("#Name");

                                    $("#student-picture").text(fullname);

                                    $("#student-code").val($("#UserName").val());

                                    $("#student-career").val($("#SelectedCareer").text());

                                    $("#student-dni").val($("#Dni").val());
                                })
                                .fail(function (e) {
                                    //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    if (e.responseText !== null)
                                        $("#alert-text").html(e.responseText);
                                    else
                                        $("#alert-text").html(_app.constants.toastr.message.error.task);

                                    $("#m-form_alert").removeClass("m--hide").show();
                                })
                                .always(function () {
                                    mApp.unblock("#information-block");
                                });
                        }
                    });
                }
            },
            select: {
                init: function () {
                    this.faculties.init();
                },
                faculties: {
                    init: function () {
                        $.ajax({
                            url: "/api/facultades/get".proto().parseURL()
                        }).done(function (result) {

                            $(".select2-faculties").select2({
                                placeholder: "Facultades",
                                minimumInputLength: -1,
                                data: result.items
                            })
                                .val($("#FacultyIdValue").val())
                                .trigger("change")
                                .on("change", function () {
                                    pages.general.select.careers.init($(this).val());
                                });

                            pages.general.select.careers.init($("#FacultyIdValue").val());
                        });
                    }
                },
                careers: {
                    init: function (facultyId) {
                        $(".select2-careers").prop("disabled", true);
                        $(".select2-careers").empty();

                        $.ajax({
                            url: `/api/carreras/get/${facultyId}`.proto().parseURL()
                        }).done(function (data) {

                            $(".select2-careers").select2({
                                placeholder: "Seleccione una carrera",
                                minimumInputLength: -1,
                                data: data.items
                            });

                            if (data.items.length) {
                                $(".select2-careers").prop("disabled", true);

                                var careerId = $("#CareerId").val();

                                if (careerId !== null && careerId !== "") {
                                    $(".select2-careers").val(careerId).trigger("change");
                                    $("#CareerId").val(null).trigger("change");
                                }
                            }
                        });
                    }
                }
            },
            fileInput: {
                init: function () {
                    this.picture.init();
                },
                picture: {
                    init: function () {
                        $("#Picture").on("change",
                            function (e) {
                                var tgt = e.target || window.event.srcElement,
                                    files = tgt.files;
                                // FileReader support
                                if (FileReader && files && files.length) {
                                    var fr = new FileReader();
                                    fr.onload = function () {
                                        $("#current-picture").attr("src", fr.result);
                                    };
                                    fr.readAsDataURL(files[0]);
                                }
                                // Not supported
                                else {
                                    console.log("File Reader not supported.");
                                }
                            });
                    }
                }
            },
            datepicker: {
                init: function () {
                    $("#BirthDate").datepicker("setEndDate", moment().format(_app.constants.formats.datepickerJsMoment));
                }
            },
            init: function () {
                this.select.init();
                this.form.init();
                this.fileInput.init();
                this.datepicker.init();
            }
        },
        curriculumprogress: {
            datatable: {
                courses: {
                    object: null,
                    options: {
                        responsive: true,
                        processing: true,
                        serverSide: false,
                        filter: false,
                        lengthChange: false,
                        paging: false,
                        ordering: false,
                        orderMulti: false,
                        columnDefs: [
                            { "orderable": false, "targets": [] }
                        ],
                        language: {
                            "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                            "lengthMenu": "",
                            "infoEmpty": "",
                            "zeroRecords": "No existen registros",
                            "info": "",
                            "infoFiltered": "_MAX_ / _TOTAL_",
                            "paginate": {
                                "next": ">>",
                                "previous": "<<"
                            }
                        },
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/cursos`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON"
                        },
                        orderable: [],
                        columns: [
                            {
                                data: "year"
                            },
                            {
                                data: "code"
                            },
                            {
                                data: "course"
                            },
                            {
                                data: "credits"
                            },
                            {
                                data: null,
                                render: function (data) {
                                    return data.tries === 0 ? " - " : data.tries;
                                }
                            },
                            {
                                data: null,
                                render: function (data) {
                                    if (data.validated) {
                                        if (data.grade <= 0)
                                            return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> CE </span></a>`;
                                        else
                                            return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> ${data.grade} </span></a>`;
                                    }

                                    return data.tries === 0 ? " - " : (data.grade < 11 ? `<span style="color: red;">${data.grade}</span>` : data.grade);
                                }
                            },
                            {
                                data: null,
                                render: function (data) {
                                    return data.tries === 0 ? " - " : data.term;
                                }
                            },
                            {
                                data: "status"
                            }
                        ]
                    },
                    init: function () {
                        pages.curriculumprogress.datatable.courses.object = $("#curriculum_table").DataTable(pages.curriculumprogress.datatable.courses.options);

                        //$("#curriculum_table").on("click", ".show-equiv", function () {
                        //    var id = $(this).data("id");

                        //    $.ajax({
                        //        url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/equivalencia`.proto().parseURL(),
                        //        type: "GET",
                        //        data: {
                        //            course: id
                        //        },
                        //        success: function (data) {
                        //            $("#equivalence-data").html(data);

                        //            $("#equivalence-modal").modal("show");
                        //        },
                        //        error: function () {
                        //            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        //        }
                        //    });
                        //});
                    }
                },
                elective: {
                    object: null,
                    options: {
                        responsive: true,
                        processing: true,
                        serverSide: false,
                        filter: false,
                        lengthChange: false,
                        paging: false,
                        ordering: false,
                        orderMulti: false,
                        columnDefs: [
                            { "orderable": false, "targets": [] }
                        ],
                        language: {
                            "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                            "lengthMenu": "",
                            "infoEmpty": "",
                            "zeroRecords": "No existen registros",
                            "info": "",
                            "infoFiltered": "_MAX_ / _TOTAL_",
                            "paginate": {
                                "next": ">>",
                                "previous": "<<"
                            }
                        },
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/historial-academico/electivos`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON"
                        },
                        orderable: [],
                        columns: [
                            {
                                data: "year"
                            },
                            {
                                data: "code"
                            },
                            {
                                data: "course"
                            },
                            {
                                data: "credits"
                            },
                            {
                                data: null,
                                render: function (data) {
                                    return data.tries === 0 ? " - " : data.tries;
                                }
                            },
                            {
                                data: null,
                                render: function (data) {
                                    return data.tries === 0 ? " - " : (data.grade < 11 ? `<span style="color: red;">${data.grade}</span>` : data.grade);
                                }
                            },
                            {
                                data: null,
                                render: function (data) {
                                    return data.tries === 0 ? " - " : data.term;
                                }
                            },
                            {
                                data: "status"
                            }
                        ]
                    },
                    init: function () {
                        pages.curriculumprogress.datatable.elective.object = $("#elective_table").DataTable(pages.curriculumprogress.datatable.elective.options);
                    }
                }
            },
            init: function () {
                $("#uploaddigital").on("click", function () {
                    $(".cp-document-file-label").html("Seleccione un archivo");
                    $("#uploaddigital-modal").modal("show");
                });
                $(".cp-document-file").on("change", function () {
                    $(this).valid();
                    var fileName = $(this).val();
                    $(this).next().html(fileName);
                });
                pages.curriculumprogress.datatable.courses.init();
                pages.curriculumprogress.datatable.elective.init();
                pages.curriculumprogress.form.academicHistoryDocument.init();
            },
            form: {
                academicHistoryDocument: {
                    object: null,
                    clear: function () {
                        $(".cp-document-file-label").html("Seleccione un archivo");
                        this.object.resetForm();
                    },
                    init: function () {
                        //$("#downdload_curriculum_student").on("click", function () {
                        //    $.ajax({
                        //        url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/archivo-alumno`,
                        //        type: "GET"
                        //    })
                        //        .done(function (e) {
                        //            if (e === null || e === undefined) {
                        //                toastr.error("El alumno no tiene un documento asociado", "Errro");
                        //            }
                        //            else {
                        //                var url = `/tutor/tutorados/detalle/${studentid}/situacion-academica/archivo-alumno/descargar`;
                        //                window.location.href = url;
                        //            }
                        //        });
                        //});

                        //this.object = $("#uploaddigital-form").validate({
                        //    submitHandler: function (form, e) {
                        //        e.preventDefault();
                        //        var formData = new FormData($(form).get(0));
                        //        mApp.block("#uploaddigital-form");

                        //        $.ajax({
                        //            url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/archivo-alumno`,
                        //            type: "GET"
                        //        })
                        //            .done(function (e) {
                        //                console.log(e);
                        //                if (e === null || e === undefined) {
                        //                    $.ajax({
                        //                        url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/adjuntar-archivo`,
                        //                        type: "POST",
                        //                        data: formData,
                        //                        contentType: false,
                        //                        processData: false
                        //                    }).done(function () {
                        //                        $(".modal").modal("hide");
                        //                        $(".m-alert").addClass("m--hide");
                        //                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        //                        pages.curriculumprogress.form.academicHistoryDocument.clear();

                        //                        $("#hasFile").val(true);
                        //                    }).fail(function (error) {
                        //                        if (error.responseText !== null && error.responseText !== "") $("#uploaddigital_form_msg_txt").html(error.responseText);
                        //                        else $("#uploaddigital_form_msg_txt").html(_app.constants.ajax.message.error);
                        //                        $("#uploaddigital_form_msg").removeClass("m--hide").show();
                        //                    }).always(function () {
                        //                        mApp.unblock("#uploaddigital-form");
                        //                    });
                        //                }
                        //                else {
                        //                    swal({
                        //                        type: "warning",
                        //                        title: "Actualmente existe un archivo.",
                        //                        text: "¿Desea actualizarlo?.",
                        //                        confirmButtonText: "Aceptar",
                        //                        showCancelButton: true,
                        //                        showLoaderOnConfirm: true,
                        //                        allowOutsideClick: () => !swal.isLoading(),

                        //                        preConfirm: () => {
                        //                            return new Promise(() => {
                        //                                $.ajax({
                        //                                    url: `/tutor/tutorados/detalle/${studentid}/situacion-academica/adjuntar-archivo`,
                        //                                    type: "POST",
                        //                                    data: formData,
                        //                                    contentType: false,
                        //                                    processData: false
                        //                                }).done(function () {
                        //                                    $(".modal").modal("hide");
                        //                                    $(".m-alert").addClass("m--hide");
                        //                                    pages.curriculumprogress.form.academicHistoryDocument.clear();
                        //                                    swal({
                        //                                        type: "success",
                        //                                        title: "Completado",
                        //                                        text: "Archivo actualizado satisfactoriamente.",
                        //                                        confirmButtonText: "Aceptar"
                        //                                    });
                        //                                }).fail(function (error) {
                        //                                    if (error.responseText !== null && error.responseText !== "") $("#uploaddigital_form_msg_txt").html(error.responseText);
                        //                                    else $("#uploaddigital_form_msg_txt").html(_app.constants.ajax.message.error);
                        //                                    $("#uploaddigital_form_msg").removeClass("m--hide").show();
                        //                                }).always(function () {
                        //                                    mApp.unblock("#uploaddigital-form");
                        //                                });
                        //                            });
                        //                        }
                        //                    }).then(function (e) {
                        //                        if (e.dismiss) {
                        //                            mApp.unblock("#uploaddigital-form");
                        //                        }
                        //                    });
                        //                }
                        //            });
                        //        //}


                        //    }
                        //});
                    }
                }
            },
            clear: function () {
                pages.curriculumprogress.datatable.courses.object = null;
                pages.curriculumprogress.datatable.elective.object = null;
            }
        },
        studentSituation: {
            init: function () {
                pages.studentSituation.academicCicles.init();
                pages.studentSituation.electiveCourses.init();
            },
            academicCicles: {
                options: {
                    data: {
                        type: "remote",
                        source: {
                            read: {
                                method: "GET",
                                url: ""
                            }
                        },
                        pageSize: 10,
                        saveState: {
                            cookie: true,
                            webstorage: true,
                        }
                    },
                    pagination: false,
                    columns: [
                        {
                            field: "course",
                            title: "Curso",
                            width: 200,
                            sortable: false
                        },
                        {
                            field: "credits",
                            title: "Total",
                            textAlign: "center",
                            width: 80,
                            sortable: false
                        },
                        {
                            field: "try",
                            title: "N° de Veces",
                            textAlign: "center",
                            width: 120,
                            sortable: false
                        },
                        {
                            field: "grade",
                            title: "Promedio Final",
                            textAlign: "center",
                            width: 120,
                            sortable: false
                        },
                        {
                            field: "term",
                            title: "Ciclo",
                            textAlign: "center",
                            width: 80,
                            sortable: false
                        },
                        {
                            field: "status",
                            title: "Estado",
                            textAlign: "center",
                            width: 100,
                            sortable: false,
                            template: function (row) {
                                return row.status ? "Cumplido" : "Pendiente";
                            }
                        }
                    ]
                },
                datatable: {
                    init: {
                        all: function () {
                            $(".academic-year-datatable").each(function (index, datatable) {
                                var ayid = $(datatable).data("ayid");
                                var studentId = location.pathname.match(/(.{0,8}-.{0,4}-.{0,4}-.{0,4}-.{0,12})/).pop();
                                pages.studentSituation.academicCicles.options.data.source.read.url = `/api/alumnos/${studentId}/situacion/nivel/${ayid}/get`.proto().parseURL();
                                datatable.id = `academic-year-${index}`;
                                datatable.dataset.number = index;
                                $("#" + datatable.id).mDatatable(pages.studentSituation.academicCicles.options);
                            });
                        }
                    },
                    events: {
                        load: function () {
                            $(".academic-year-datatable").on("m-datatable--on-init", function () {
                                var totalCredits = 0;
                                var allApproved = true;

                                $(`#${this.id} td[data-field="credits"]`).each(function () {
                                    var value = $(this).text();
                                    if (!isNaN(value) && value.length > 0 && !isNaN(parseInt(value))) {
                                        totalCredits += parseInt(value);
                                    }
                                });

                                $(`#${this.id} td[data-field="status"`).each(function () {
                                    var value = $(this).text();
                                    if (value.length > 0) {
                                        allApproved = allApproved && (value === "Cumplido");
                                    }
                                });

                                var num = $(this).data("number");
                                var oldTitle = $(`#m-accordion-title-${num}`).text();
                                $(`#m-accordion-title-${num}`).html(`${oldTitle}&emsp;<i class="fa fa-angle-double-right"></i>&emsp;${totalCredits} créditos`);
                                var iconClass = (allApproved ? "fa fa-check" : "fa fa-exclamation-triangle");
                                $(`#m-accordion-icon-${num}`).html(`<i class="${iconClass}"></i>`);
                                $(`#m-accordion-icon-${num}`).addClass(allApproved ? "text-success" : "text-warning");
                            });
                        }
                    }
                },
                init: function () {
                    pages.studentSituation.academicCicles.datatable.init.all();
                    pages.studentSituation.academicCicles.datatable.events.load();
                },
            },
            electiveCourses: {
                options: {
                    data: {
                        type: "remote",
                        source: {
                            read: {
                                method: "GET",
                                url: "".proto().parseURL()
                            }
                        },
                        pageSize: 10,
                        saveState: {
                            cookie: true,
                            webstorage: true,
                        }
                    },
                    pagination: false,
                    columns: [
                        {
                            field: "course",
                            title: "Curso",
                            width: 200,
                            sortable: false
                        },
                        {
                            field: "academicYear",
                            title: "Nivel",
                            width: 70,
                            textAlign: "center",
                            sortable: false
                        },
                        {
                            field: "credits",
                            title: "Créditos",
                            textAlign: "center",
                            width: 80,
                            sortable: false
                        },
                        {
                            field: "try",
                            title: "N° de Veces",
                            textAlign: "center",
                            width: 100,
                            sortable: false
                        },
                        {
                            field: "grade",
                            title: "Promedio Final",
                            textAlign: "center",
                            width: 120,
                            sortable: false
                        },
                        {
                            field: "term",
                            title: "Ciclo",
                            textAlign: "center",
                            width: 80,
                            sortable: false
                        },
                        {
                            field: "status",
                            title: "Estado",
                            textAlign: "center",
                            width: 100,
                            sortable: false,
                            template: function (row) {
                                return row.status ? "Cumplido" : "-";
                            }
                        }
                    ]
                },
                datatable: {
                    init: {
                        all: function () {
                            var studentId = location.pathname.match(/(.{0,8}-.{0,4}-.{0,4}-.{0,4}-.{0,12})/).pop();
                            pages.studentSituation.electiveCourses.options.data.source.read.url = `/tutor/tutorados/detalle/${studentId}/situacion-academica/electivos`.proto().parseURL();
                            $(".elective-courses-datatable").mDatatable(pages.studentSituation.electiveCourses.options);
                        }
                    }
                },
                init: function () {
                    pages.studentSituation.electiveCourses.datatable.init.all();
                }
            }

        },
        schedule: {
            fullcalendar: {
                object: null,
                settings: {
                    allDaySlot: false,
                    aspectRatio: 2,
                    businessHours: {
                        dow: [1, 2, 3, 4, 5, 6],
                        end: "24:00",
                        start: "07:00"
                    },
                    columnFormat: "dddd",
                    defaultView: "agendaWeek",
                    editable: false,
                    eventRender: function (event, element) {
                        if (element.hasClass("fc-day-grid-event")) {
                            element.data("content", event.description);
                            element.data("placement", "top");
                            mApp.initPopover(element);
                        } else if (element.hasClass("fc-time-grid-event")) {
                            element.find(".fc-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                        } else if (element.find(".fc-list-item-title").length !== 0) {
                            element.find(".fc-list-item-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                        }

                        var fc_title = element.find(".fc-title").clone().children().remove().end().text();

                        element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                    },
                    events: {
                        className: "m-fc-event--primary",
                        error: function () {
                            toastr.error("Ocurrió un problema con el servidor", "Error");
                        },
                        url: `/tutor/tutorados/detalle/${studentid}/horario/get?termId=${termId}`.proto().parseURL()
                    },
                    //eventClick: function (calEvent, jsEvent, view) {
                    //    form.detail.load(calEvent.id);
                    //},
                    firstDay: 1,
                    header: false,
                    //contentHeight: 725,
                    height: 500,
                    locale: "es",
                    maxTime: "24:00:00",
                    minTime: "07:00:00",
                    monthNames: monthNames,
                    dayNames: dayNames,
                    monthNamesShort: monthNamesShort,
                    dayNamesShort: dayNamesShort,
                    slotDuration: "00:30:00",
                    timeFormat: "h(:mm)A"
                },
                settings2: {
                    allDaySlot: false,
                    aspectRatio: 2,
                    businessHours: {
                        dow: [1, 2, 3, 4, 5, 6],
                        end: "24:00",
                        start: "07:00"
                    },
                    columnFormat: "dddd",
                    defaultView: "agendaDay",
                    editable: false,
                    eventRender: function (event, element) {
                        if (element.hasClass("fc-day-grid-event")) {
                            element.data("content", event.description);
                            element.data("placement", "top");
                            mApp.initPopover(element);
                        } else if (element.hasClass("fc-time-grid-event")) {
                            element.find(".fc-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                        } else if (element.find(".fc-list-item-title").length !== 0) {
                            element.find(".fc-list-item-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                        }

                        var fc_title = element.find(".fc-title").clone().children().remove().end().text();

                        element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                    },
                    events: {
                        className: "m-fc-event--primary",
                        error: function () {
                            toastr.error("Ocurrió un problema con el servidor", "Error");
                        },
                        url: `/tutor/tutorados/detalle/${studentid}/horario/get`.proto().parseURL()
                    },
                    //eventClick: function (calEvent, jsEvent, view) {
                    //    form.detail.load(calEvent.id);
                    //},
                    firstDay: 1,
                    header: {
                    },
                    //contentHeight: 725,
                    height: 730,
                    locale: "es",
                    maxTime: "24:00:00",
                    minTime: "07:00:00",
                    monthNames: monthNames,
                    dayNames: dayNames,
                    monthNamesShort: monthNamesShort,
                    dayNamesShort: dayNamesShort,
                    slotDuration: "00:30:00",
                    timeFormat: "h(:mm)A"
                },
                init: function () {
                    if ($(window).width() < 960) {
                        pages.schedule.fullcalendar.object = $("#schedule-calendar").fullCalendar(pages.schedule.fullcalendar.settings2);
                    }
                    if ($(window).width() > 960) {
                        pages.schedule.fullcalendar.object = $("#schedule-calendar").fullCalendar(pages.schedule.fullcalendar.settings);
                    }
                }
            },

            datatable: {
                courses: {
                    object: null,
                    options: {
                        //serverSide: false,                 
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/horario/cursos`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON",
                            data: function (data) {
                                data.termId = termId
                            }
                        },
                        orderable: [],
                        columns: [
                            {
                                title: "Curso",
                                data: "course"
                            },
                            {
                                title: "Total",
                                data: "total"
                            },
                            {
                                title: "Dictadas",
                                data: "dictated"
                            },
                            //{
                            //    title: "Asistidas",
                            //    data: "assisted"
                            //},
                            {
                                title: "Faltas",
                                data: "absences"
                            },
                            {
                                title: "% Faltas",
                                data: "absencePercentage",
                                render: function (data) {
                                    return `${data} %`;
                                }

                            },
                            {
                                title: "Opciones",
                                data: null,
                                render: function (data) {
                                    return `<button data-id="${data.id}" class="btn btn-primary m-btn m-btn--icon m-btn--icon-only btn-assistance" title="Ver faltas"><i class="la la-eye"></i></button>`;
                                }
                            }
                        ]
                    },
                    init: function () {
                        this.object = $("#course-assistance-table").DataTable(this.options);

                        $("#course-assistance-table").on("click", ".btn-assistance", function () {
                            var id = $(this).data("id");
                            $('#section-id').val(id);

                            pages.schedule.datatable.assistance.load();

                            $("#assistance-modal").modal("show");
                        });
                    }
                },
                assistance: {
                    object: null,
                    options: {
                        serverSide: false,
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/horario/detalle`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON",
                            data: function (data) {
                                data.sectionId = $('#section-id').val()
                            },
                            dataSrc: ""
                        },
                        columns: [
                            {
                                title: "Semana",
                                data: "weekNumber"
                            },
                            {
                                title: "Sesión",
                                data: "classNumber"
                            },
                            {
                                title: "Fecha",
                                data: "date"
                            },
                            {
                                title: "Día",
                                data: "weekDay"
                            },
                            {
                                title: "Estado",
                                data: null,
                                render: function (data) {
                                    //if (data) {
                                    return `<span class="m--font-danger">Falta</span>`
                                    //} else {
                                    //    return `<span class="m--font-primary">Asistió</span>`
                                    //}
                                }
                            },
                        ]
                    },
                    load: function () {
                        if (this.object == null) {
                            this.object = $("#assistance-detail-table").DataTable(this.options);
                        }
                        else {
                            this.object.clear().draw();;
                            this.object.ajax.reload();
                        }
                    }
                }
            },
            init: function () {
                pages.schedule.fullcalendar.init();
                pages.schedule.datatable.courses.init();
            }
        },
        studentSections: {
            datatable: {
                courses: {
                    object: null,
                    options: {
                        //serverSide: false,                 
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/matriculas/get?termId=${termId}`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON"
                        },
                        orderable: [],
                        columns: [
                            {
                                title: "Ciclo",
                                data: "academicYear"
                            },
                            {
                                title: "Código",
                                data: "code"
                            },
                            {
                                title: "Curso",
                                data: "course"
                            },
                            {
                                title: "Sección",
                                data: "section"
                            },
                            {
                                title: "Créditos",
                                data: "credits"
                            },
                            {
                                title: "N° vez",
                                data: "try"
                            },
                            {
                                title: "Profesor",
                                data: "teacherName"
                            },
                            {
                                title: "Opciones",
                                data: null,
                                render: function (data) {
                                    return `<button data-id="${data.id}" data-object="${data.proto().encode()}" class="btn btn-primary m-btn m-btn--icon m-btn--icon-only btn-grades"><i class="la la-eye" title="Ver notas"></i></button>`;
                                }
                            }
                        ],
                        rowCallback: function (row, data, index) {
                            if (data.disapproved) {
                                $(row).closest("tr").css("background-color", "#ffb8226e");
                            }
                            if (data.risk) {
                                $(row).closest("tr").css("background-color", "#f4516c9e");
                            }
                        },
                    },
                    init: function () {
                        this.object = $("#student-section-table").DataTable(this.options);

                        $("#student-section-table").on("click", ".btn-grades", function () {
                            var id = $(this).data("id");
                            var object = $(this).data("object");
                            object = object.proto().decode();

                            $('#student-section').val(id);

                            console.log(object);
                            $('#teacher-name').html(object.teacherName);
                            $('#teacher-email').html(object.teacherEmail);
                            $('#teacher-department').html(object.teacherDepartment);

                            pages.studentSections.datatable.grades.load();

                            $("#grades-modal").modal("show");
                        });
                    }
                },
                grades: {
                    object: null,
                    options: {
                        serverSide: false,
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/matriculas/notas/get`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON",
                            data: function (data) {
                                data.studentSectionId = $('#student-section').val()
                            },
                            dataSrc: ""
                        },
                        orderable: [],
                        columns: [
                            {
                                title: "Evaluación",
                                data: "name"
                            },
                            {
                                title: "Nota",
                                data: "grade"
                            },
                        ]
                    },
                    load: function () {
                        if (this.object == null) {
                            this.object = $("#grades-table").DataTable(this.options);
                        }
                        else {
                            this.object.ajax.reload();
                        }
                    }
                }
            },
            init: function () {
                this.datatable.courses.init();
                //pages.studentSections.datatable.courses.init();
                //pages.curriculumprogress.datatable.elective.init();
                //pages.curriculumprogress.form.academicHistoryDocument.init();
            },
            clear: function () {
                this.datatable.courses.object = null;
                this.datatable.grades.object = null;
            }
        },
        reports: {
            charts: {
                averageGrades: {
                    init: function () {
                        //mApp.block(".m-portlet__body", "Cargando...");
                        $.ajax({
                            url: (`/tutor/tutorados/detalle/${studentid}/reportes/ultimos-promedios/get`).proto().parseURL(),
                            data: {
                                termId: $("#termId").val(),
                                courseId: $('#courseId').val(),
                                curriculumId: $("#curriculumId").val(),
                                academicYear: $("#academicyear-select").val()
                            }
                        })
                            .done(function (data) {
                                Highcharts.chart('container', {
                                    //chart: {
                                    //    type: 'column'
                                    //},
                                    title: {
                                        text: 'Reporte de Promedio Ponderado Semestral'
                                    },
                                    //tooltip: {
                                    //    formatter: function () {
                                    //        return '<b>' + this.x + ' ptos</b>: ' + this.y + ' estudiantes.<br/><sapn>' + (this.y / data.totalstudents * 100).toFixed(2) + '% del total</span><br/><sapn> Percentil: ' + arraycumulative[this.point.index].toFixed(2) + '%</span>';
                                    //    }
                                    //},
                                    yAxis: {
                                        title: {
                                            enabled: true,
                                            text: 'Nota',
                                            style: {
                                                fontWeight: 'normal'
                                            }
                                        }
                                    },
                                    xAxis: {
                                        categories: data.categories,
                                        labels: {
                                            formatter: function () {
                                                return this.value;
                                            }
                                        }
                                    },
                                    series: [{
                                        name: 'PPS',
                                        data: data.data
                                    }]
                                });
                            })
                            .fail(function (e) {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            })
                            .always(function () {
                                //mApp.unblock(".m-portlet__body");
                            });
                    }
                }
            },
            init: function () {
                this.charts.averageGrades.init();
            },
            clear: function () {
            }
        },
        sessions: {
            datatable: {
                session: {
                    object: null,
                    options: {
                        //serverSide: false,                 
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/sesiones/get?termId=${termId}`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON"
                        },
                        orderable: [],
                        columns: [
                            {
                                title: "Fecha",
                                data: "date"
                            },
                            {
                                title: "Hora",
                                data: "session"
                            },
                            {
                                title: "Asistencia",
                                data: "attended"
                            },
                            {
                                title: "Referido a",
                                data: "referredTo"
                            },
                            {
                                title: "Referido el",
                                data: "referredAt"
                            },
                            {
                                title: "Tipo",
                                data: "type"
                            },
                            {
                                title: "Opciones",
                                data: null,
                                render: function (data) {
                                    return `<button data-object="${data.proto().encode()}" class="btn btn-primary m-btn m-btn--icon m-btn--icon-only btn-observation" title="Ver observación"><i class="la la-eye"></i></button>`;
                                }
                            }
                        ],
                    },
                    init: function () {
                        this.object = $("#sessions-table").DataTable(this.options);

                        $("#sessions-table").on("click", ".btn-observation", function () {
                            var object = $(this).data("object");
                            object = object.proto().decode();

                            $('#session-observation').text(object.observations);
                            $("#observation-modal").modal("show");
                        });
                    }
                }
            },
            init: function () {
                this.datatable.session.init();
            },
            clear: function () {
                this.datatable.session.object = null;
            }
        },
        problems: {
            datatable: {
                problem: {
                    object: null,
                    options: {
                        //serverSide: false,                 
                        ajax: {
                            url: `/tutor/tutorados/detalle/${studentid}/problemas/get?termId=${termId}`.proto().parseURL(),
                            type: "GET",
                            dataType: "JSON"
                        },
                        orderable: [],
                        columns: [
                            {
                                title: "Categoría",
                                data: "category"
                            },
                            {
                                title: "Problema",
                                data: "problem"
                            },
                            {
                                title: "Fecha",
                                data: "date"
                            },
                            {
                                title: "Indentificado por",
                                data: "tutor"
                            },
                        ],
                    },
                    init: function () {
                        this.object = $("#problems-table").DataTable(this.options);
                    }
                }
            },
            init: function () {
                this.datatable.problem.init();
            },
            clear: function () {
                this.datatable.problem.object = null;
            }
        },
        clear: function () {
            pages.curriculumprogress.clear();
            pages.studentSections.clear();
        }
    };

    return {
        init: function () {
            events.init();
        },
        load: function () {
            //pages.reportcard.datatable.courses.load();
        }
    };
}();

$(function () {
    InitApp.init();
});