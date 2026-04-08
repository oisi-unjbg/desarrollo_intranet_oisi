var InitApp = function () {
    var datatable = {
        medicalAppointment: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/alumno/citas-medicas/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Doctor",
                        data: "doctorFullName"
                    },
                    {
                        title: "Fecha Inicio",
                        data: "startTimeMedicalCare"
                    },
                    {
                        title: "Fecha Fin",
                        data: "endTimeMedicalCare"
                    },
                    {
                        title: "Atendida",
                        data: null,
                        orderable: true,
                        render: function (data) {
                            var template = "";

                            if (data.attended) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">Sí</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">No</span>`
                            } 
                            return template;
                        }
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.medicalAppointment.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.medicalAppointment.reload();
            });
        }
    };


    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})