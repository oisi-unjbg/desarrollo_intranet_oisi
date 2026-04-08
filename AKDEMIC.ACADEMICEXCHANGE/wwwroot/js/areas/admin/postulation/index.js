var initApp = function () {


    var datatable = {
        postulation: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/postulaciones/get`.proto().parseURL(),
                    data: function (data) {
                        data.search = $("#search").val();
                        data.scholarshipId = $("#selectScholarship").val();
                        data.state = $("#selectStates").val();
                    }
                },
                columns: [
                    {
                        orderable: false,
                        data: null,
                        title: "Nombre Postulante",
                        render: function (row) {
                            var result = "";
                            if (row.user.id === null) {
                                result = row.postulationInformation.fullName;
                            } else {
                                result = row.user.fullName;
                            }
                            return result;
                        }
                    },
                    {
                        orderable: false,
                        data: null,
                        title: "Email",
                        render: function (row) {
                            var result = "";
                            if (row.user.id === null) {
                                result = row.postulationInformation.email;
                            } else {
                                result = row.user.email;
                            }
                            return result;
                        }
                    },
                    {
                        orderable: false,
                        data: "questionnaire.scholarship.name",
                        title: "Beca"
                    },
                    {
                        orderable: false,
                        data: "parsedCreatedAt",
                        title: "Fecha Postulación"
                    },
                    {
                        orderable: false,
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            var tpm = "-";
                            if (row.state === 0) {
                                tpm = "<span class='m-badge m-badge--info m-badge--wide'>Pendiente</span>";
                            }
                            if (row.state === 1) {
                                tpm = "<span class='m-badge m-badge--warning m-badge--wide'>Observado</span>";
                            }
                            if (row.state === 2) {
                                tpm = "<span class='m-badge m-badge--success m-badge--wide'>Aprobado</span>";
                            }
                            if (row.state === 3) {
                                tpm = "<span class='m-badge m-badge--danger m-badge--wide'>Rechazado</span>";
                            }
                            return tpm;

                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        sortable: false,
                        filterable: false,
                        render: function (row) {
                            return `<button data-id='${row.id}' class='ml-1 btn btn-secondary btn-sm m-btn--icon btn-answers'><i class='la la-eye'></i></button>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var scholarshipId = $("#selectScholarship").val();
                            var state = $("#selectStates").val();

                            var url = `/admin/postulaciones/excel?scholarshipId=${scholarshipId}&state=${state} `;

                            window.open(url, "_blank");
                        }
                    },
                    {
                        text: "PDF",
                        action: function () {
                            var scholarshipId = $("#selectScholarship").val();
                            var state = $("#selectStates").val();

                            var url = `/admin/postulaciones/getPDF?scholarshipId=${scholarshipId}&state=${state} `;

                            window.open(url, "_blank");
                        }
                    },
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            },
            init: function () {
                this.object = $("#postulants-datatable").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#postulants-datatable").on("click", '.btn-answers', function () {
                    var postulationId = $(this).data("id");
                    window.location.href = `/admin/postulaciones/detalles/${postulationId}`.proto().parseURL();
                });
            }
        },
        init: function () {
            this.postulation.init();
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulation.reload();
            });
        }
    };
    var select = {
        scholarship: {
            events: {
                onChange: function () {
                    $("#selectScholarship").on("change", function () {
                        datatable.postulation.reload();
                    });
                },
                load: function () {
                    $.ajax({
                        url: "/get/becas",
                        type: "GET"
                    })
                        .done(function (e) {
                            $("#selectScholarship").select2({
                                placeholder: "Seleccionar beca...",
                                allowClear: true,
                                data: e.items
                            });
                        });
                },
                init: function () {
                    this.load();
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        states: {
            events: {
                onChange: function () {
                    $("#selectStates").on("change", function () {
                        datatable.postulation.reload();
                    });
                },
                load: function () {
                    $("#selectStates").select2({
                        minimumResultsForSearch: -1
                    });
                },
                init: function () {
                    this.load();
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.scholarship.init();
            this.states.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
            select.init();
        },
        reloadTable: function () {
            datatable.postulation.reload();
        }
    }
}();


$(function () {
    initApp.init();
});