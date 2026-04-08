var InitApp = function () {

    var totalAmount = 0;
    var availableAmount = 0;

    var datatable = {
        months: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: true,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 50,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                ajax: {
                    url: "/reportes/carga-banco/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.year = $("#year-select").val();
                    }
                },
                columns: [
                    {
                        title: "Mes",
                        data: "name"
                    },
                    {
                        title: "Estado",
                        data: "loaded",
                        render: function (data) {
                            if (data) {
                                return `<span class="m-badge m-badge--success m-badge--wide"> Cargado </span>`;

                            }
                            return `<span class="m-badge m-badge--metal m-badge--wide"> Sin cargar </span>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        textAlign: "right",
                        render: function (data) {
                            if (data.loaded) {
                                return `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-detail" data-month="${data.id}"><span><i class="la la-edit"></i><span> Detalle </span></span></button>`;
                            }
                            return '-';

                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-detail', function (e) {
                    var month = $(this).data("month");
                    var year = $("#year-select").val();

                    $("#year").val(year);
                    $("#month").val(month);

                    fullcalendar.month.load();

                    $("#month-modal").modal("show");
                });
            },
            load: function () {
                if (this.object === null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        years: {
            init: function () {
                $.ajax({
                    url: "/reportes/carga-banco/anios/get".proto().parseURL()
                }).done(function (data) {
                    $("#year-select").select2({
                        data: data,
                        minimumResultsForSearch: -1
                    });
                });
            }
        }
    };

    var fullcalendar = {
        month: {
            object: null,
            options: {
                locale: "es",
                //height: 500,
                //header: false,
                header: {
                    left: 'title',
                    //center: 'title',
                    right: ''
                },
                editable: false,
                firstDay: 1,
                //businessHours: {
                //    dow: [1, 2, 3, 4, 5, 6], // Lunes - Sabado (0=Domingo)
                //    start: "07:00", // hora inicial
                //    end: "24:00" // hora fin
                //},
                defaultView: "month",
                allDaySlot: false,
                //minTime: "07:00:00",
                //maxTime: "24:00:00",
                //slotDuration: "00:30:00",
                columnFormat: "dddd",
                monthNames: ["Enero", "Febrero", "Marzo", "Abril",
                    "Mayo", "Junio", "Julio", "Agosto",
                    "Setiembre", "Octubre", "Noviembre", "Diciembre"],
                dayNames: ["Domingo", "Lunes", "Martes", "Miércoles",
                    "Jueves", "Viernes", "Sábado"],
                //hiddenDays: [0],
                events: {
                    url: `/reportes/carga-banco/mes/detalle/get`.proto().parseURL(),
                    data: function () {
                        return {
                            year: $('#year').val(),
                            month: $('#month').val()
                        };
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                },
                //eventRender: function (event, element) {
                //    if (element.hasClass("fc-day-grid-event")) {
                //        element.data("content", event.title);
                //        element.data("placement", "top");
                //        mApp.initPopover(element);
                //    } else if (element.hasClass("fc-time-grid-event")) {
                //        element.find(".fc-title").append('<div class="fc-description">' + event.title + "</div>");
                //    } else if (element.find(".fc-list-item-title").lenght !== 0) {
                //        element.find(".fc-list-item-title").append('<div class="fc-description">' + event.title + "</div>");
                //    }
                //}
            },
            init: function () {
                this.object = $("#m_calendar").fullCalendar(this.options);
            },
            load: function () {
                if (this.object == null) {
                    this.init();
                }
                else
                    $("#m_calendar").fullCalendar("refetchEvents");

                $("#m_calendar").fullCalendar('gotoDate', `${$("#year").val()}-${$("#month").val()}-15`);
            }
        }
    }
    var event = {

        init: function () {
            $("#btn-show").on("click", function () {
                datatable.months.load();
            });
        }
    };

    return {
        init: function () {
            //datatable.budget.init();
            event.init();
            select.years.init();
        }
    };
}();

$(function () {
    InitApp.init();
});