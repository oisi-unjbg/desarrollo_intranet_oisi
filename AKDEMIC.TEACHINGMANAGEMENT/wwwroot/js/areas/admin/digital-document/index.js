var documents = function () {
    var datatable;

    var options = {
        search: {
            input: $("#search")
        },
        data: {
            type: 'remote',
            source: {
                read: {
                    method: 'GET',
                    url: `/admin/documentos-digitales/get`.proto().parseURL(),
                },
            }
        },
        columns: [
            {
                field: 'title',
                title: 'Título',
            },
            {
                field: 'type',
                title: 'Tipo',
            },
            {
                field: 'classD',
                title: 'Clase',
            },
            {
                field: 'careerName',
                title: 'Escuela Profesional',
            },
            {
                field: 'options',
                title: 'Opciones',
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {


                    var tmp = '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> ' +
                              '<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'

                    return tmp;
                }
            }
        ]
    };



    var events = {

        careers: {
            init: function () {
            $.ajax({
                url: "/solo-carreras/v2/get?includeTitle=false".proto().parseURL()
                }).done(function (data) {
                    $(".carrerid-select2").select2({
                        data: data.items
                    });
                });
            }
        },
        init: function () {

            $('#document-modal-form .type-select2').select2({
                minimumInputLength: 0,
                placeholder: 'Tipo',
            });

            $('#document-modal-form .classd-select2').select2({
                minimumInputLength: 0,
                placeholder: 'Clase',
            });

            $('#document-modal-form .type-select2').select2({
                minimumInputLength: 0,
                placeholder: 'Tipo',
            });

            $('#document-modal-form .classd-select2').select2({
                minimumInputLength: 0,
                placeholder: 'Clase',
            });

            $("#document-modal-form .type-select2").val(null).trigger("change");
            $("#document-modal-form .classd-select2").val(null).trigger("change");



            $('#document-modal-create').on('shown.bs.modal', function (e) {
            });

            $('.btn-add').on('click', function () {
                $("#DocumentTitle").html("Nuevo documento")
                $("#document-modal-form input[name=Name]").val("");
            });

            datatable.on('click', '.btn-edit', function () {
                $("#DocumentTitle").html("Editar documento")
                var id = $(this).data("id");
                $.ajax({
                    type: "GET",
                    url: `/admin/documentos-digitales/get/${id}`.proto().parseURL(),
                    success: function (data) {
                        $("#document-modal-form input[name=Id]").val(data.id);
                        $("#document-modal-form input[name=Title]").val(data.title);
                        $("#document-modal-form input[name=Year]").val(data.year);
                        $("#document-modal-form input[name=NResolution]").val(data.nResolution);
                        $("#document-modal-form select[name=Type]").val(data.type).trigger('change');
                        $("#document-modal-form select[name=Class]").val(data.class).trigger('change');
                        $("#document-modal-form select[name=CareerId]").val(data.careerId).trigger('change');
                        $("#document-modal").modal('show');
                    }

                });
                

            });

            var validator = $("#document-modal-form").validate({
                submitHandler: function (form, event) {
                    event.preventDefault();
                    $("#btnSave").addLoader();
                    form.submit();
                }
            });

            $("#document-modal").on("hidden.bs.modal", function () {
                validator.resetForm();
            })

            datatable.on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "El documento será eliminado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarla',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/documentos-digitales/delete/${id}`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.reload();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El documento ha sido eliminado con éxito',
                                        confirmButtonText: 'Ok'
                                    });
                                }
                            });
                        })
                    }
                });
            });

events.careers.init();
        }
    };

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    }
}();

$(function () {
    documents.init();
});