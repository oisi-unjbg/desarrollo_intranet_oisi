var PostulantsTable = function () {

    var datatable;


    var datatableLoad = {
        load: function () {
            options.data.source.read.url = ("/simulacro/getPostulants/" + $("#select_term").val()).proto().parseURL();
            if (datatable !== null) datatable.destroy();   
            datatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    }; 

    var options = {
        data: {
            type: "remote",
            source: {
                read: {
                    method: "POST",
                    url: ("/simulacro/getPostulants/" + $("#select_term").val()).proto().parseURL()
                }
            }
        },
        sortable: false,
        columns: [
            {
                field: "fullName",
                title: "Nombre",
                width: 200,
                template: "{{paternalSurname}} {{maternalSurname}}, {{name}}"
            },
            {
                field: "dni",
                title: "DNI",
                width: 100
            },
            {
                field: "career",
                title: "Escuela Profesional",
                width: 100
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += '<a href="/simulacro/editar/'+row.id+'" data-id="' + row.id + '"class="btn btn-info btn-sm m-btn m-btn--icon btn-edit"><span><i class="la la-edit"></i><span>Editar</span></span></a>';
                    template += '<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>';

                    return template;
                }
            }

        ]

    }

    var events = {
        init: function () {
            console.log("EVENTS");
            datatable.on("click", ".btn-delete", function () {
                var id = $(this).data('id');
                console.log(id);
                swal({
                    title: "¿Está seguro?",
                    text: "La postulación será eliminada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                url: ("/simulacro/delete/" + id).proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La área ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer la área tiene información relacionada"
                                    });
                                }

                            });
                        });
                    }
                })
            });
        }
    }

    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                return $.ajax({
                    url: ("/simulacro/getterms").proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.terms
                    });

                    $("#select_term").on("change", function () {
                        datatableLoad.load();
                    });
                })
            }
        }
    }

    return {
        init: function () { 
            datatable = $(".m-datatable").mDatatable(options);
            select.init();
            events.init();
        }
    }
}();

jQuery(document).ready(function () {
    PostulantsTable.init();
});