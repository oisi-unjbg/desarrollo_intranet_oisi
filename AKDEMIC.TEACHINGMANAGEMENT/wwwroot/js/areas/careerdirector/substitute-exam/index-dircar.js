var ReportApp = function () {

    var datatable = {
        tableId: "#exams-datatable",
        currentObject: null,
        options: {
            destroy: true,
            ajax: {
                data: function (data, settings) {
                    data["termId"] = $(".select2-terms").val();
                },
                url: `${location.href}/get`,
                type: "GET"
            },
            columns: [
                {
                    data: "userName",
                    name: "userName",
                    title: "Usuario",
                    orderable: false
                },
                {
                    data: "fullName",
                    name: "fullName",
                    title: "Nombre",
                    orderable: false
                },
                {
                    data: "courseName",
                    name: "courseName",
                    title: "Curso",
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
                //{
                //    data: "Actions",
                //    orderable: false,
                //    width: "250px"
                //}
            ],
            //columnDefs: [
            //    {
            //        targets: -1,
            //        className: 'text-center',
            //        title: "Acciones",
            //        orderable: false,
            //        render: function (a, b, row) {
            //            if (row.status === 0) {
            //                return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit"><span><i class="la la-eye"></i><span>Editar</span></span></button> '
            //                    + `<button data-id="` + row.id + `" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete"><span><i class="la la-eye"></i><span>Eliminar</span></span></button>`;
            //            }

            //            return "--";
            //        }
            //    }
            //],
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
            //$(datatable.tableId).on("click", ".btn-edit", function () {
            //    var id = $(this).data("id");

            //    $.ajax({
            //        url: `${location.href}/${id}/get`,
            //        type: "get"
            //    })
            //        .done(function (data) {
            //            $("#uId").val(data.id);

            //            $.ajax({
            //                url: `${location.href}/alumnos/${data.studentId}/cursos`,
            //                type: "get"
            //            }).done(function (data2) {
            //                $('#uStudentId').append(new Option(data.studentName, data.studentId, false, false)).trigger('change');
            //                select2.courses.onUpdate.object = $("#uCourseId").select2({
            //                    data: data2
            //                }).prop("disabled", false);
            //            });

            //            $("#uPaymentReceipt").val(data.paymentReceipt);
            //            $("#uUnderpin").val(data.underpin);
            //            $("#request-modal-edit").modal("show");
            //        });
            //});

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
        terms: {
            currentValue: _app.constants.guid.empty,
            events: function () {
                $(".select2-terms").change(function () {
                    select2.terms.currentValue = $(this).val();

                    //if (select2.careers.currentValue === _app.constants.guid.empty) {
                    //    select2.courses.destroy();
                    //    select2.courses.disabled();
                    //    select2.courses.initialize();
                    //} else {
                    //    select2.courses.updateData();
                    //}

                    datatable.updating.run();
                });
            },
            initialize: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type: "get"
                })
                    .done(function (data) {
                        $(".select2-terms").select2({
                            data: data.items
                        });

                        if (data.selected) {
                            $(".select2-terms").val(data.selected).trigger("change");
                        }
                    });
            },
            run: function () {
                this.initialize();
                this.events();
            }
        },
        courses: {
            onCreate: {
                object: null,
                update: function () {
                    if (select2.courses.onCreate.object !== null) {
                        select2.courses.onCreate.object.select2("destroy");
                    }

                    $.ajax({
                        url: `${location.href}/alumnos/${$("#cStudentId").val()}/cursos`,
                        type: "get"
                    }).done(function (data) {
                        select2.courses.onCreate.object = $("#cCourseId").select2({
                            data: data
                        }).prop("disabled", false);
                    });
                }
            },
            onUpdate: {
                object: null,
                update: function () {
                    if (select2.courses.onUpdate.object !== null) {
                        select2.courses.onUpdate.object.select2("destroy");
                    }

                    $.ajax({
                        url: `${location.href}/alumnos/${$("#uStudentId").val()}/cursos`,
                        type: "get"
                    }).done(function (data) {
                        select2.courses.onUpdate.object = $("#uCourseId").select2({
                            data: data
                        }).prop("disabled", false);
                    });
                }
            }
        },
        students: {
            run: function () {
                $("#cStudentId").select2({
                    ajax: {
                        delay: 1000,
                        url: `${location.href}/alumnos`,
                        allowClear: true,
                        dropdownParent: $("#request-modal-create")
                    }
                })
                    .change(function () {
                        select2.courses.onCreate.update();
                    });
                $("#uStudentId").select2({
                    ajax: {
                        delay: 1000,
                        url: `${location.href}/alumnos`,
                        allowClear: true,
                        dropdownParent: $("#request-modal-edit")
                    }
                })
                    .change(function () {
                        select2.courses.onUpdate.update();
                    });
            }
        },
        run: function () {
            this.students.run();
            this.terms.run();
        }
    };

    var modalManagement = {
        createModal: {
            run: function () {
                var currentForm = $("#request-modal-create-form").validate({
                    rules: {
                        studentId: {
                            required:true
                        },
                        courseId: {
                            required: true
                        },
                        paymentReceipt: {
                            required: true
                        },
                        description: {
                            required: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);

                        $(form).ajaxSubmit({
                            success: function (message) {
                                datatable.currentObject.draw();
                                toastr.success(message);
                                currentForm.resetForm();
                                $("#request-modal-create").modal("hide");
                                $("#cStudentId").val(null).trigger("change");
                                $("#cCourseId").val(null).prop("disabled", false).trigger("change");
                                mApp.unblock(form);
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText);
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        updateModal: {
            run: function () {
                var currentForm = $("#request-modal-edit-form").validate({
                    rules: {
                        studentId: {
                            required: true
                        },
                        courseId: {
                            required: true
                        },
                        paymentReceipt: {
                            required: true
                        },
                        description: {
                            required: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);

                        $(form).ajaxSubmit({
                            success: function (message) {
                                datatable.currentObject.draw();
                                toastr.success(message);
                                currentForm.resetForm();
                                $("#request-modal-edit").modal("hide");
                                $("#uStudentId").val(null).trigger("change");
                                $("#uCourseId").val(null).prop("disabled", false).trigger("change");
                                mApp.unblock(form);
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText);
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        run: function () {
            this.updateModal.run();
            this.createModal.run();
        }
    };

    return {
        run: function () {
            datatable.events();
            select2.run();
            //modalManagement.run();
            //datatable.initialize();
            //reportManagement.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});