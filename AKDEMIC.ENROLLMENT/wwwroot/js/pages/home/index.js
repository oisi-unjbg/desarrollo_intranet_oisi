var Trends = function () {
    var loadGraph = function () {

    }

    var loadTopFaculties = function () {

    }

    return {
        init: function () {
            loadGraph();
            loadTopFaculties();
        }
    }
}();

var SecondSection = function () {

    // Round
    function roundNumber(num, scale) {
        if (!("" + num).includes("e")) {
            return +(Math.round(num + "e+" + scale) + "e-" + scale);
        } else {
            var arr = ("" + num).split("e");
            var sig = ""
            if (+arr[1] + scale > 0) {
                sig = "+";
            }
            return +(Math.round(+arr[0] + "e" + sig + (+arr[1] + scale)) + "e-" + scale);
        }
    }

    var loadDailyPostulants = function () {
        $.ajax({
            url: "/postulacionesdiarias"
        }).done(function (result) {
            dayliPostulants(result);
        });
    }

    var loadTopCareers = function () {
        $.ajax({
            url: "/topcarreras"
        }).done(function (result) {
            topCareers(result);
        });
    }

    var loadProfitShare = function () {
        $.ajax({
            url: "/mediospopulares"
        }).done(function (result) {
            profitShare(result);
        });
    }

    var profitShare = function (result) {
        if ($('#m_chart_profit_share').length == 0) {
            return;
        }

        var value1 = result.data[0];
        var value2 = result.data[1];
        var value3 = result.data[2];
        var total = value1 + value2 + value3;
        var labels = result.labels;
        $("#profit-total").text(total);

        if (total == 0) {
            $("#profit-label1").text("0% " + labels[0]);
            $("#profit-label2").text("0% " + labels[1]);
            $("#profit-label3").text("0% " + labels[2]);
        } else {
            $("#profit-label1").text(roundNumber(value1 / total * 100, 0) + "% " + labels[0]);
            $("#profit-label2").text(roundNumber(value2 / total * 100, 0) + "% " + labels[1]);
            $("#profit-label3").text(roundNumber(value3 / total * 100, 0) + "% " + labels[2]);
        }


        var chart = new Chartist.Pie('#m_chart_profit_share', {
            series: [{
                value: value1,
                className: 'custom',
                meta: {
                    color: "#00c5dc"
                }
            },
            {
                value: value2,
                className: 'custom',
                meta: {
                    color: "#ffb822"
                }
            },
            {
                value: value3,
                className: 'custom',
                meta: {
                    color: "#716aca"
                }
            }
            ],
            labels: labels
        }, {
            donut: true,
            donutWidth: 17,
            showLabel: false
        });

        chart.on('draw', function (data) {
            if (data.type === 'slice') {
                // Get the total path length in order to use for dash array animation
                var pathLength = data.element._node.getTotalLength();

                // Set a dasharray that matches the path length as prerequisite to animate dashoffset
                data.element.attr({
                    'stroke-dasharray': pathLength + 'px ' + pathLength + 'px'
                });

                // Create animation definition while also assigning an ID to the animation for later sync usage
                var animationDefinition = {
                    'stroke-dashoffset': {
                        id: 'anim' + data.index,
                        dur: 1000,
                        from: -pathLength + 'px',
                        to: '0px',
                        easing: Chartist.Svg.Easing.easeOutQuint,
                        // We need to use `fill: 'freeze'` otherwise our animation will fall back to initial (not visible)
                        fill: 'freeze',
                        'stroke': data.meta.color
                    }
                };

                // If this was not the first slice, we need to time the animation so that it uses the end sync event of the previous animation
                if (data.index !== 0) {
                    animationDefinition['stroke-dashoffset'].begin = 'anim' + (data.index - 1) + '.end';
                }

                // We need to set an initial value before the animation starts as we are not in guided mode which would do that for us

                data.element.attr({
                    'stroke-dashoffset': -pathLength + 'px',
                    'stroke': data.meta.color
                });

                // We can't use guided mode as the animations need to rely on setting begin manually
                // See http://gionkunz.github.io/chartist-js/api-documentation.html#chartistsvg-function-animate
                data.element.animate(animationDefinition, false);
            }
        });

        // For the sake of the example we update the chart every time it's created with a delay of 8 seconds
        chart.on('created', function () {
            if (window.__anim21278907124) {
                clearTimeout(window.__anim21278907124);
                window.__anim21278907124 = null;
            }
            window.__anim21278907124 = setTimeout(chart.update.bind(chart), 15000);
        });
    }

    var topCareers = function (result) {
        if (result !== undefined && result.length !== 0) {
            $("#title1").text(result[0].name);
            $("#subtitle1").text("Facultad de " + result[0].name);
            $("#number1").text(result[0].number + " postulantes");

            $("#title2").text(result[1].name);
            $("#subtitle2").text("Facultad de " + result[1].name);
            $("#number2").text(result[1].number + " postulantes");

            $("#title3").text(result[2].name);
            $("#subtitle3").text("Facultad de " + result[2].name);
            $("#number3").text(result[2].number + " postulantes");
        }
    }

    var dayliPostulants = function (result) {
        var chartData = {
            labels: result.labels,
            datasets: [{
                //label: 'Dataset 1',
                backgroundColor: "#28a745",
                data: result.data
            }]
        };

        var chartContainer = $('#m_chart_daily_sales');

        if (chartContainer.length == 0) {
            return;
        }

        var chart = new Chart(chartContainer, {
            type: 'bar',
            data: chartData,
            options: {
                title: {
                    display: false,
                },
                tooltips: {
                    intersect: false,
                    mode: 'nearest',
                    xPadding: 10,
                    yPadding: 10,
                    caretPadding: 10
                },
                legend: {
                    display: false
                },
                responsive: true,
                maintainAspectRatio: false,
                barRadius: 4,
                scales: {
                    xAxes: [{
                        display: false,
                        gridLines: false,
                        stacked: true
                    }],
                    yAxes: [{
                        display: false,
                        stacked: true,
                        gridLines: false
                    }]
                },
                layout: {
                    padding: {
                        left: 0,
                        right: 0,
                        top: 0,
                        bottom: 0
                    }
                }
            }
        });
    }
    return {
        init: function () {
            loadDailyPostulants();
            loadTopCareers();
            loadProfitShare();
        }
    }
}();

var Rectification = function () {
    var datatable = {
        rectifications: {
            object: null,
            options: {
                ajax: {
                    url: "/rectificaciones-pendientes".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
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
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/rectificacion-matricula/alumno/editar/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Continuar </span></span></a> `;;
                        }
                    }

                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#search").doneTyping(function () {
                    datatable.rectifications.reload();
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.rectifications.init();
        }
    };
}();

$(function () {
    SecondSection.init();

    Rectification.init();

    $.ajax({
        url: `/periodo/total-matriculados`,
        type: "GET"
    })
        .done(function (e) {
            $(".total_enrollment_text").removeClass("d-none");
            $("#total_enrollment").text(e);
        })
});
