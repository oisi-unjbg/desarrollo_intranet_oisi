var InitApp = function () {
    var modal = {
        create: {
            object: $("#create-existing-form").validate({
                submitHandler: function (formElements, e) {
                    $("#btnCreateExisting").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(formElements).attr("action"),
                        type: "POST",
                        data: $(formElements).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.tutor.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnCreateExisting").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $("#btnCreateExisting").removeLoader();
                    });
                }
            }),
            show: function () {
                $("#btnCreateExisting").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {                
                modal.create.object.resetForm();
                $("#create-existing-form select[name=CareerId]").val(0).trigger("change");
                $(".select2-academicDepartment").val(0).trigger("change");
                $(".select2-teachers").empty();
                $(".select2-students").empty();
                $('#create-existing-form input[type=radio][name=Type]').val(1).trigger("change")
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        init: function () {
            this.create.events();
        }
    };


    var radioButtons = {
        init: function () {
            this.events();
        },
        events: function () {
            $('#create-existing-form input[type=radio][name=Type]').change(function () {
                if (this.value == '1') {
                    $("#teacher-div").show();
                    $("#student-div").hide();
                    $("#academicDepartment-div").show();
                    $(".select2-teachers").prop('required', true);
                    $(".select2-students").prop('required', false);

                }
                else if (this.value == '2') {
                    $("#teacher-div").hide();
                    $("#student-div").show();
                    $("#academicDepartment-div").hide();
                    $(".select2-teachers").prop('required', false);
                    $(".select2-students").prop('required', true);
                }
            });
        }
    };


    var report = {
        excel: function () {
            let careerId = $("#career-filter").val();
            let type = $("#type-filter").val();

            $.fileDownload(`/admin/tutores/get/reporte-excel`.proto().parseURL(), {
                httpMethod: 'GET',
                data: {
                    careerId: careerId,
                    type: type
                },
                successCallback: function (url) {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                },
                failCallback: function (responseHtml, url) {
                    toastr.error("No se pudo descargar el archivo", "Error");
                }
            });
        }
    };

    var datatable = {
        tutor: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/tutores/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#career-filter").val();
                        data.type = $("#type-filter").val();
                        data.search = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                dom: 'Bfrtip',
                bFilter: false,
                buttons: [
                    {
                        text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                        action: function (e, dt, node, config) {
                            report.excel();
                        }
                    },
                ],
                columns: [
                    {
                        title: "Foto",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            if (row.picture)
                                tmp += `<img src="/imagenes/${row.picture}" width="50px" />`;
                            else
                                tmp += `<img src="/images/demo/user.png" width="50px" />`;
                            return tmp;
                        }
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/admin/tutores/${data.userId}/detalle`.proto().parseURL();
                            //Detalle
                            template += `<a class='btn btn-accent m-btn btn-sm  m-btn--icon-only' href='${detailUrl}' `;
                            template += `<span><i class="la la-eye"></i><span>Detalle</span></span></a> `;
                            //Delete
                            template += `<button type="button" `;
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.userId + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El tutor será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/admin/tutores/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        datatable.tutor.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El tutor ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errormessage.responseText
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            }
        },
        init: function () {
            this.tutor.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutor.reload();
            });
        }
    };

    var select2 = {
        init: function () {
            this.careers.init();
            this.type.init();
            this.academicDepartments.init();
            this.teachers.init();
            this.students.init();
        },
        teachers: {
            init: function (id) {
                $(".select2-teachers").select2({

                    ajax: {
                        data: function (params) {
                            console.log(params);
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 400,
                        type: "GET",
                        url: `/api/profesores/departamento-academico/${id}/select2/get`.proto().parseURL()
                    },
                    placeholder: "Profesor",
                    dropdownParent: $("#addModal"),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });
            }
        },
        students: {
            init: function () {
                $(".select2-students").select2({
                    ajax: {
                        data: function (params) {
                            console.log(params);
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 500,
                        type: "GET",
                        url: `/api/alumnos/carreras/${null}/select2/get`.proto().parseURL()
                    },
                    placeholder: "Alumno",
                    dropdownParent: $("#addModal"),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });
            }
        },
        careers: {
            init: function () {
                this.filter.init();
                this.modal.init();
            },
            filter: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: "/api/carreras/get".proto().parseURL()
                    }).done(function (result) {
                        $("#career-filter").select2({
                            data: result.items,
                        });
                    });
                },
                events: function () {
                    $("#career-filter").on("change", function (e) {
                        datatable.tutor.reload();
                    });
                }
            },
            modal: {
                init: function () {
                    this.load();
                },
                load: function () {
                    $.ajax({
                        url: "/api/carreras/get".proto().parseURL()
                    }).done(function (result) {
                        $("#create-existing-form select[name=CareerId]").select2({
                            data: result.items,
                            dropdownParent: $("#addModal")
                        });
                    });
                },
            }
        },
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/departamento-academico/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-academicDepartment").select2({
                        data: result.items,
                        dropdownParent: $("#addModal")
                    });
                });
            },
            events: function () {
                $(".select2-academicDepartment").on("change", function (e) {
                    let id = $(this).val();
                    select2.teachers.init(id);
                });
            }
        },
        type: {
            init: function () {
                $("#type-filter").select2();
            },
            events: function () {
                $("#type-filter").on("change", function () {
                    datatable.tutor.reload();
                });
            }

        }
    }

    return {
        init: function () {
            modal.init();
            datatable.init();
            search.init();
            select2.init();
            radioButtons.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

