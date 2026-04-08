var ReportApp = function () {

    var datatable = {
        tableId: "#exams-datatable",
        currentObject: null,
        options: {
            destroy: true,
            ajax: {
                data: function (data, settings) {
                    data["courseId"] = $(".select2-courses").val();
                    data["statusId"] = $(".select2-status").val();
                },
                url: `${location.href}/get`,
                type: "GET"
            },
            columns: [
                {
                    data: "courseName",
                    name: "courseName",
                    title: "Curso",
                    orderable: false
                },
                {
                    data: "sectionCode",
                    name: "sectionCode",
                    title: "Seccion",
                    orderable: false
                },
                {
                    data: "studentName",
                    name: "studentName",
                    title: "Alumno",
                    orderable: false
                },
                {
                    data: "status",
                    name: "status",
                    title: "Estado",
                    orderable: false,
                    render: function (data, type, row, meta) {
                        var status = row.status;
                        if (status === 0) {
                            return `<span class="m-badge m-badge--info m-badge--wide">Registrado</span>`;
                        } else if (status === 1) {
                            return `<span class="m-badge m-badge--success m-badge--wide">Evaluado</span>`;
                        } else {
                            return "";
                        }
                    }
                },
                {
                    data: "Actions",
                    orderable: false,
                    width: "250px"
                }
            ],
            columnDefs: [
                {
                    targets: -1,
                    className: 'text-center',
                    title: "Acciones",
                    orderable: false,
                    render: function (a, b, row) {
                        if (row.status === 0) {
                            return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit"><span><i class="la la-eye"></i><span>Evaluar</span></span></button>';
                        } else {
                            return '--'
                        }
                    }
                }
            ],
            drawCallback: function () {
                datatable.updating.fired = false;
            }
        },
        updating: {
            fired: false,
            run: function () {
                if (datatable.currentObject === null) {
                    datatable.initialize();
                    datatable.updating.fired = true;
                    return;
                }

                if (datatable.updating.fired) {
                    return;
                }

                datatable.updating.fired = true;
                datatable.currentObject.draw();
            }
        },
        initialize: function () {
            datatable.currentObject = $(datatable.tableId).DataTable(datatable.options);
        },
        events: function () {
            $(datatable.tableId).on("click", ".btn-edit", function () {
                var id = $(this).data("id");

                $.ajax({
                    url: `${location.href}/${id}/get`,
                    type: "get"
                })
                    .done(function (data) {
                        $("#cId").val(data.id);
                        $("#StudentName").text(data.studentName);
                        $("#CourseName").text(data.coursName);
                        $("#request-modal-create").modal("show");
                    });
            });

            //$(datatable.tableId).on("click", ".btn-delete", function () {
            //    var id = $(this).data("id");
            //    console.log(id);
            //    swal({
            //        title: '¿Está seguro?',
            //        text: "La solicitud será eliminada",
            //        type: 'warning',
            //        showCancelButton: true,
            //        confirmButtonText: 'Sí, eliminarlo',
            //        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
            //        cancelButtonText: 'Cancelar',
            //        showLoaderOnConfirm: true,
            //        allowOutsideClick: () => !swal.isLoading(),
            //        preConfirm: () => {
            //            return new Promise((resolve) => {
            //                $.ajax({
            //                    url: `${location.href}/${id}/eliminar`,
            //                    type: "POST",
            //                    success: function (result) {
            //                        datatable.currentObject.draw();
            //                        swal({
            //                            type: 'success',
            //                            title: 'Completado',
            //                            text: 'La solicitud ha sido eliminada con éxito',
            //                            confirmButtonText: 'Excelente'
            //                        });
            //                    },
            //                    error: function (errormessage) {
            //                        swal({
            //                            type: 'error',
            //                            title: 'Error',
            //                            confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
            //                            confirmButtonText: 'Entendido',
            //                            text: 'Al parecer la solicitud tiene información relacionada.'
            //                        });
            //                    }
            //                });
            //            })
            //        }
            //    });
            //});
        }
    };

    var select2 = {
        sections: {
            currentValue: _app.constants.guid.empty,
            events: function () {
                $(".select2-status").change(function () {
                    select2.sections.currentValue = $(this).val();
                    datatable.updating.run();
                });
            },
            initialize: function () {
                $(".select2-sections").select2();
                $(".select2-status").select2();
            },
            update: function () {
                $.ajax({
                    url: `${location.href}/cursos/${$(".select2-courses").val()}/secciones`,
                    type: "get"
                })
                    .done(function (data) {
                        $(".select2-sections").select2({
                            data: data.items
                        })
                            .prop("disabled", false);
                    });
            },
            run: function () {
                this.initialize();
                this.events();
            }
        },
        courses: {
            object: null,
            run: function () {
                if (select2.courses.object !== null) {
                    select2.courses.object.select2("destroy");
                }

                $.ajax({
                    url: `${location.href}/cursos`,
                    type: "get"
                }).done(function (data) {
                    select2.courses.object = $(".select2-courses").select2({
                        data: data
                    })
                        .prop("disabled", false)
                        .change(function () {
                            select2.sections.update();
                            datatable.updating.run();
                        });
                    datatable.updating.run();
                });
            }
        },
        run: function () {
            this.sections.run();
            this.courses.run();
        }
    };

    var modalManagement = {
        createModal: {
            run: function () {
                var currentForm = $("#request-modal-create-form").validate({
                    rules: {
                        Score: {
                            required: true,
                            range: [0, 14]
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                swal({
                    title: '¿Está seguro?',
                    text: `La nota(${$(form).find("#cScore").val()}) será asignada.`,
                    type: 'info',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, asignar',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: $(form).attr("action"),
                                data: $(form).serialize(),
                                type: "POST",
                                success: function (result) {
                                    currentForm.resetForm();
                                    datatable.currentObject.draw();
                                    $("#request-modal-create").modal("hide");
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'La nota ha sido asignada',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
                                    currentForm.resetForm();
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: errormessage.reponseText
                                    });
                                }
                            });
                        })
                    }
                });


                    }
                });
            }
        },
        run: function () {
            this.createModal.run();
        }
    };

    return {
        run: function () {
            datatable.events();
            select2.run();
            modalManagement.run();
            //datatable.initialize();
            //reportManagement.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});