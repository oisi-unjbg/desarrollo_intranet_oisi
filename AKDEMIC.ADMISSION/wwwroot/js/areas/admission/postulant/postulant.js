var PostulantTable = function () {
    var postulantsDatatable = null;

    var options = {
        search: {
            input: $("#search")
        },
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: "/admision/postulantes/get".proto().parseURL()
                }
            },
            pageSize: 50,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        columns: [
            {
                field: "fullName",
                title: "Nombre",
                template: "{{paternalSurname}} {{maternalSurname}}, {{name}}"
            },
            {
                field: "dni",
                title: "DNI",
                width: 70
            },
            {
                field: "career",
                title: "Escuela Profesional"
            },
            {
                field: "admissionType",
                title: "Tipo de Admisión"
            },
            {
                field: "accepted",
                title: "Aceptado",
                width: 80,
                textAlign: "center",
                template: function (row) {
                    return (row.accepted) ? "Sí" : "No";
                }
            },
            {
                field: "paidadmission",
                title: "Pagado",
                textAlign: "center",
                template: function (row) {
                    var btn = `<button data-obj='${row.proto().encode()}' class='btn btn-success m-btn btn-sm m-btn--icon btn-pay'><i class="la la-dollar"></i> Pagar</button>`;

                    return (row.paidadmission == true) ? "Sí" : btn;
                }
            },
            {
                field: "photo",
                title: "Foto",
                width: 80,
                textAlign: "center",
                template: function (row) {
                    return (row.photo == true) ? "Sí" : "No";
                }
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                width: 200,
                template: function (row) {
                    var template = "";
                    var carneUrl = `/admision/postulantes/generar-carne/${row.id}`.proto().parseURL();
                    if (row.deletedAt == null) {
                        template += `<button data-obj='${row.proto().encode()}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> `;
                        template += `<a href='${carneUrl}' class='btn btn-brand btn-sm m-btn m-btn--icon' target="_blank"><span><i class='la la-user'></i><span>Carné</span></span></a> `;
                        template += `<button data-obj='${row.proto().encode()}' class='btn btn-danger btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete'><i class="la la-trash"></i></button>`;
                    }
                    return template;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            this.destroy();
            var termId = $("#select_term").val();
            var discapacityId = $("#select_discapacity").val();

            options.data.source.read.url = `/admision/postulantes/get?tid=${termId}&did=${discapacityId}`.proto().parseURL();
            postulantsDatatable = $(".m-datatable").mDatatable(options);
            this.initEvents();
        },
        destroy: function () {
            if (postulantsDatatable !== null) {
                postulantsDatatable.destroy();
                postulantsDatatable = null;
            }
        },
        initEvents: function () {
            postulantsDatatable.on("click",
                ".btn-edit",
                function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    location.href = `/admision/postulantes/${obj.id}/editar`;
                });

            postulantsDatatable.on("click",
                ".btn-delete",
                function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name} ${obj.paternalSurname} ${obj.maternalSurname}`;
                    swal({
                        title: "¿Está seguro?",
                        text: `El postulante ${fullName} será eliminado`,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: ("/admision/postulantes/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id
                                    },
                                    success: function () {
                                        postulantsDatatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El postulante ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el postulante tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

            postulantsDatatable.on("click",
                ".btn-pay",
                function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name} ${obj.paternalSurname} ${obj.maternalSurname}`;
                    swal({
                        title: "Realizar el pago del postulante",
                        text: `Se realizará el pago del postulante ${fullName}. Ingresar datos adicionales:`,
                        input: 'text',
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Pagar",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: (data) => {

                            console.log(data);

                            return new Promise(() => {
                                $.ajax({
                                    url: "/admision/postulantes/pagar/post".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: obj.id,
                                        text: data
                                    },
                                    success: function () {
                                        postulantsDatatable.reload();

                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El pago del postulante se registró con éxito.",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el postulante tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.discapacity.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get"
                }).done(function (result) {
                    $("#select_term").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    });
                    if (result.selected) {
                        $("#select_term").val(result.selected);
                    }
                    $("#select_term").on("change",
                        function () {
                            datatable.init();
                        }).trigger("change");
                });
            }
        },
        discapacity: {
            init: function () {
                $("#select_discapacity").select2({
                    minimumResultsForSearch: -1
                });

                $("#select_discapacity").on("change", function () {
                    datatable.init();
                });
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    };
}();

window.onload = function () {
    PostulantTable.init();
};