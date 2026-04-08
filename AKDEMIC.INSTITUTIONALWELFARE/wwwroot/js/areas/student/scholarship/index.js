var index = function () {
    var datatable = {
        scholarship: {
            object: null,
            options: {
                ajax: {
                    url: "/estudiante/becas/get",
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "applicationStart",
                        title: "Fec. Inicio"
                    },
                    {
                        data: "applicationEnd",
                        title: "Fec. Fin"
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            let template = "";
                            if (row.isApplicant) {
                                if (row.postulantStatus == 1) {
                                    template += `<span class="m-badge m-badge--info m-badge--wide">Postulado</span>`;
                                } else if (row.postulantStatus == 2) {
                                    template += `<span class="m-badge m-badge--success m-badge--wide">Aceptado</span>`;
                                } else {
                                    template += `<span class="m-badge m-badge--danger m-badge--wide">Denegado</span>`;
                                }
                            } else {
                                template += `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                            }

                            return template;
                        }
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            let template = "";
                            if (row.isApplicant) {
                                template += `<a href='/estudiante/becas/detalle/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-eye'></i>Ver Postulación</span></a> `;
                            } else {
                                template += `<a href='/estudiante/becas/detalle/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-user-plus'></i>Postular</span></a> `;
                            }
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.scholarship.object.ajax.reload();
            },
            init: function () {
                datatable.scholarship.object = $("#datatable").DataTable(datatable.scholarship.options);
            }
        },
        init: function () {
            datatable.scholarship.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.scholarship.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});