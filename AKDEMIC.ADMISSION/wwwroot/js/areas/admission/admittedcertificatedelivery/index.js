var InitApp = function () {
    var datatable = {
        postulantAdmitted: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admision/constancia-admitidos/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.applicationTermId = $("#applicationTerms").val();
                        data.proofOfIncomeStatus = $("#proofOfIncomeStatus").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Modalidad",
                        data: "admissionType"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Est. Constancia",
                        data: null,
                        render: function (data) {
                            var status = {
                                0: { title: data.proofOfIncomeStatusText, class: " m-badge--metal" },
                                1: { title: data.proofOfIncomeStatusText, class: " m-badge--success" },
                                2: { title: data.proofOfIncomeStatusText, class: " m-badge--danger" },
                                3: { title: data.proofOfIncomeStatusText, class: " m-badge--primary" },
                            };
                            return `<span class="m-badge ${status[data.proofOfIncomeStatus].class} m-badge--wide">${status[data.proofOfIncomeStatus].title}</span>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.proofOfIncomeStatus == 1) {
                                //Entregar Constancia
                                template += `<button type="button" `;
                                template += "class='btn btn-primary btn-pickUp ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Entregar</span></span></button> ";
                            }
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
                $("#data-table").on('click', '.btn-pickUp', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "Se cambiará al estado de Entregada",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, entregarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: (`/admision/constancia-admitidos/${id}/entregar`).proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La estado ha cambiado a entregado",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.postulantAdmitted.reload());
                                    },
                                    error: function (errormessage) {
                                        let errorText = "No se ha podido procesar su consulta";
                                        if (errormessage.responseText != null) {
                                            errorText = errormessage.responseText
                                        }

                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errorText
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });
            }
        },
        init: function () {
            this.postulantAdmitted.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulantAdmitted.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.applicationTerms.init();
            this.proofOfIncomeStatus.init();
        },
        applicationTerms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $("#applicationTerms").select2({
                        data: data.items,
                    });  
                });
            },
            events: function () {
                $("#applicationTerms").on("change", function () {
                    datatable.postulantAdmitted.reload();
                });
            }
        },
        proofOfIncomeStatus: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {

                $.ajax({
                    url: ("/estado-constancia/get").proto().parseURL()
                }).done(function (data) {
                    $("#proofOfIncomeStatus").select2({
                        data: data,
                    });
                });
            },
            events: function () {
                $("#proofOfIncomeStatus").on("change", function () {
                    datatable.postulantAdmitted.reload();
                });
            }
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})