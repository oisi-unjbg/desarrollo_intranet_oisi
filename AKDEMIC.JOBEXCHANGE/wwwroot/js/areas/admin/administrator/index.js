var AdministratorManagement = function () {
    var private = {
        objects: {}
    };
    var select2 = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                select2.careers.load();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,                        
                        dropdownParent: $('#create_modal')
                    });
                    $("#careers").select2({
                        data: result.items,                        
                    });
                    $("#careers").prepend(`<option value=${null} selected='selected'>Todas</option>`);

                    $(".select2-careers").trigger('change');
                    $("#careers").on('change', function () {
                        private.objects["tbl-data"].draw();
                    });

                });

                //$(".select2-careers").on('change', function () {
                //    var id = $(this).val();
                //    $.ajax({
                //        url: `/profesores/get/${id}`.proto().parseURL()
                //    }).done(function (result) {
                //        console.log(result.items);
                //        $(".select2-teachers").empty();
                //        $(".select2-teachers").select2({
                //            data: result.items,                            
                //            dropdownParent: $('#create_modal')
                //        });
                //    });
                //});
                $('.select2-teachers').select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/getUsersWithOutStudents").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.results
                            };
                            //return {
                            //    results: $.map(result, function (item) {
                            //        return {
                            //            text: item.text,
                            //            id: item.id
                            //        }
                            //    })
                            //};
                        },
                        escapeMarkup: function (markup) {
                            return markup;
                        },
                        minimumInputLength: 1
                    }
                });    


            }
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/administracion/lista-coordinadores-bolsa`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.careerId = $("#careers").val();
            }
        },
        columns: [

            { data: "userName" },
            { data: "fullName" },
            { data: "career" },
            {                
                data: null,
                render: function (data, type, row, meta) {
                    if (row.phoneNumber == null || row.phoneNumber === "") {
                        return `--`
                    } else {
                        return `${row.phoneNumber}`;
                        
                    }
                }

            },
            {
                data: null,
                render: function (data, type, row, meta) {
                    if (row.workerCondition != null) {
                        return `${row.workerCondition}`;
                    } else {
                        return `--`
                    }
                    
                }

            },
            {
                data: null,
                render: function (data, type, row, meta) {
                    //<button data-toggle="modal" data-target="#EditAbilityModal" data-id="${data.id}" class="btn btn-info edit"> Editar </button>
                    return `<button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#create-form").validate({
                submitHandler: function (form) {
                    $("#btnSubmitCreate").addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/administracion/agregar-coordinador`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#create_modal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#btnSubmitCreate").removeLoader();
                        }
                    });
                }
            });

        }
        //,
        //edit: function () {
        //    $("#edit-ability-form").validate({
        //        rules: {
        //            'Description': {
        //                pattern: /^[a-zA-Z0-9]*$/
        //            }
        //        },
        //        submitHandler: function (form) {
        //            $.ajax({
        //                type: "POST",
        //                url: `/admin/gestion-de-habilidades/editar-habilidad`.proto().parseURL(),
        //                data: $(form).serialize(),
        //                success: function () {
        //                    $("#EditAbilityModal").modal('hide');
        //                    private.objects["tbl-data"].draw();
        //                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        //                },
        //                error: function () {
        //                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
        //                }
        //            });
        //        }
        //    });
        //}

    };
    var exportExcel = function () {
        $(".btn-excel").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admin/administracion/reporte-excel`.proto().parseURL(), {
                httpMethod: 'GET',
                successCallback: function (url) {
                    $btn.removeLoader();
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                },
                failCallback: function (responseHtml, url) {
                    $btn.removeLoader();
                    toastr.error("No se econtraron datos para la generación del excel", "Error");
                }
            });

        });
    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El coordinador será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/administracion/eliminar-coordinadores`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: aid
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            //private.objects["tbl-data"].on("click", ".edit",
            //    function () {
            //        var aid = $(this).data("id");
            //        $.ajax({
            //            url: `/admin/gestion-de-habilidades/obtener-habilidad/${aid}`.proto().parseURL(),
            //            type: "GET",
            //            success: function (data) {
            //                $("#edit-ability-form input[id='Description']").val(data.description);
            //                $("#edit-ability-form input[name='Id']").val(data.id);
            //            }
            //        });

            //    });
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
            select2.init();
            dataTable.init();            
            inputs.init();
            validate.add();
            exportExcel();
        }
    };
}();

$(function () {
    AdministratorManagement.init();
});