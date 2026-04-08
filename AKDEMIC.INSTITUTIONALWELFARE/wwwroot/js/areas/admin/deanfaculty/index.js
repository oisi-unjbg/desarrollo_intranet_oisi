var DeanFacultyManagement = function () {
    var private = {
        objects: {}
    };

    var select = function () {

        $("#userId_a").select2({
            dropdownParent: $("#AddDeanFacultyModal"),
            width: "100%",            
            ajax: {
                url: "/admin/gestion-de-decanos/obtener-usuarios".proto().parseURL(),
                dataType: "json",
                data: function (params) {
                    return {
                        term: params.term,
                        page: params.page
                    };
                },
                processResults: function (data, params) {
                    return {
                        results: data.items.results
                    };
                },
                cache: true
            },
            escapeMarkup: function (markup) {
                return markup;
            }
            
        });

        //$("#userId_e").select2({
        //    dropdownParent: $("#EditDeanFacultyModal"),
        //    width: "100%",       
        //    ajax: {
        //        url: "/admin/gestion-de-decanos/obtener-usuarios".proto().parseURL(),
        //        dataType: "json",
        //        data: function (params) {
        //            return {
        //                term: params.term,
        //                page: params.page
        //            };
        //        },
        //        processResults: function (data, params) {
        //            return {
        //                results: data.items.results
        //            };
        //        },
        //        cache: true
        //    },
        //    escapeMarkup: function (markup) {
        //        return markup;
        //    },
            
        //});

        $.ajax({
            type: 'GET',
            url: '/admin/gestion-de-decanos/obtener-facultades',
            success: function (data) {
                $("#facultyId_a").select2({
                    data: data,
                    dropdownParent: $("#AddDeanFacultyModal")
                })
                //$("#facultyId_e").select2({
                //    data: data,
                //    dropdownParent: $("#EditDeanFacultyModal")
                //})
            }
        });
        $.ajax({
            type: 'GET',
            url: '/admin/gestion-de-decanos/obtener-facultades_todas',
            success: function (data) {
                $("#facultyId_data").select2({
                    data: data
                })
                //$("#facultyId_e").select2({
                //    data: data,
                //    dropdownParent: $("#EditDeanFacultyModal")
                //})
            }
        });

        $("#facultyId_data").on('change', function () {
            private.objects["tbl-data"].draw();
        });
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/gestion-de-decanos/obtener-decanos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.facultyId = $("#facultyId_data").val();
            }
        },
        columns: [
            { data: "grade", title: "Grado" },
            { data: "userName", title: "Nombres Completos" },
            { data: "facultyName", title: "Facultad" },
            {
                data: null, title: "Opciones",
                render: function (data, type, row, meta) {
                    //return `<button data-toggle="modal" data-target="#EditAuthorityModal" data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class= "fa fa-edit"></i> </button>`;
                    return `<button  data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class= "fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find('button[type="submit"]');
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-decanos/guardar-decano`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddDeanFacultyModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#add-form")[0].reset();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                    
                }
            });

        },
        edit: function () {
            //$("#edit-form").validate({

            //    submitHandler: function (form) {
            //        var btn = $(form).find('button[type="submit"]');
            //        btn.addLoader();
            //        $.ajax({
            //            type: "POST",
            //            url: `/admin/gestion-de-decanos/editar-decano`.proto().parseURL(),
            //            data: $(form).serialize(),
            //            success: function () {
            //                $("#EditDeanFacultyModal").modal('hide');
            //                private.objects["tbl-data"].draw();
            //                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            //                $("#edit-form")[0].reset();
            //            },
            //            error: function (error) {
            //                toastr.error(error.responseText, _app.constants.toastr.title.error);
            //            },
            //            complete: function () {
            //                btn.removeLoader();
            //            }
            //        });
            //    }
            //});
        }

    };


    var events = {
        datatable_init: function () {

            private.objects["tbl-data"].on("click", ".edit",
                function () {
                //    var aid = $(this).data("id");
                //    $.ajax({
                //        url: `/admin/gestion-de-decanos/obtener-decano/${aid}`.proto().parseURL(),
                //        type: "GET",
                //        success: function (data) {
                //            $("#edit-form select[id='userId_e']").val(data.userId).trigger('change');
                //            $("#edit-form select[id='facultyId_e']").val(data.facultyId).trigger('change');
                //            $("#edit-form input[name='Id']").val(data.id);
                //        },
                //        complete: function () {
                //            $("#EditDeanFacultyModal").modal('show');
                //        }
                //    });

                });
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                        var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El registro será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: (`/admin/gestion-de-decanos/eliminar/${aid}`).proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: aid
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El registro ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        }).then(private.objects["tbl-data"].draw());
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "El registro presenta información relacionada"
                                        });
                                    },
                                   
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });

                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.add();
            validate.edit();
            select();
        }
    };
}();

$(function () {
    DeanFacultyManagement.init();
});