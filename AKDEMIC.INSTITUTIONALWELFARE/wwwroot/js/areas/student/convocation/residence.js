var residence = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/estudiante/convocatorias/datatable/get`,
                type: "GET",
                data: function (data) {
                    data.type = 2;
                    data.search = $("#search").val();
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Código"
                },
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Fecha Postulación",
                    render: function (row) {
                        var tpm = `${row.startDate} - ${row.endDate}`;
                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Fecha Convocatoria",
                    render: function (row) {
                        var tpm = `${row.postulationStartDate} - ${row.postulationEndDate}`;
                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (row) {

                        var tpm = "";

                        if (row.hasPostulated) {
                            if (row.postulationStatus == 1) {
                                tpm = `<span class="m-badge m-badge--primary m-badge--wide">Postulado</span>`;
                            }
                            else if (row.postulationStatus == 2) {
                                tpm = `<span class="m-badge m-badge--success m-badge--wide">Aceptado</span>`;
                            }
                            else if (row.postulationStatus == 3) {
                                tpm = `<span class="m-badge m-badge--danger m-badge--wide">Rechazado</span>`;
                            }
                        } else {
                            tpm = `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                        }

                        return tpm;

                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += `<a href="/estudiante/convocatorias/residencia-estudiantil/${row.id}/detalles" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Detalles"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                        return tpm;
                    }
                }
            ]
        },
        init: function () {
            datatable.object = $("#datatable").DataTable(datatable.options);
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.object.ajax.reload();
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
    residence.init();
})