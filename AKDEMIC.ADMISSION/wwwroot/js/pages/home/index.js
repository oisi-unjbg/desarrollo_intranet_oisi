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
            var obj = $("#rendering-1");
            if (result != null && result != undefined) {
                if (result.length == 0) {
                    obj.append(`<div style="text-align: center;">No se encontraron datos </div>`);
                }
                for (var i = 0; i < result.length; i++) {

                    var txt = `<div class="m-widget1__item">
                        <div class="row m-row--no-padding align-items-center">
                            <div class="col">
                                <h3 class="m-widget1__title">
                                    ${result[i].name}
                                </h3>
                                <span class="m-widget1__desc">
                                   Facultad de ${result[i].faculty}
                                </span>
                            </div>
                            <div class="col m--align-right">
                                <span class="m-widget1__number m--font-brand" id="number">
                                   ${result[i].number} postulantes
                                </span>
                            </div>
                        </div>
                    </div>`;

                    obj.append(txt);
                }

            } else {
                obj.append(`<div style="text-align: center;">No se encontraron datos </div>`);
            }
        });
    };

    var loadProfitShare = function () {
        $.ajax({
            url: "/mediospopulares"
        }).done(function (result) {
            if ($('#m_chart_profit_share').length == 0) {
                return;
            }

            var value1 = result.data[0];
            var value2 = result.data[1];
            var value3 = result.data[2];
            var value4 = result.data[3];
            var total = value1 + value2 + value3 + value4;
            var labels = result.labels;

            $("#profit-total").text(total);
            $("#profit-label1").text((total == 0) ? "0" + "% " + labels[0] : roundNumber(value1 / total * 100, 2) + "% " + labels[0]);
            $("#profit-label2").text((total == 0) ? "0" + "% " + labels[1] : roundNumber(value2 / total * 100, 2) + "% " + labels[1]);
            $("#profit-label3").text((total == 0) ? "0" + "% " + labels[2] : roundNumber(value3 / total * 100, 2) + "% " + labels[2]);
            $("#profit-label4").text((total == 0) ? "0" + "% " + labels[3] : roundNumber(value4 / total * 100, 2) + "% " + labels[3]);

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
                },
                {
                    value: value4,
                    className: 'custom',
                    meta: {
                        color: "#f4516c"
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
        });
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


$(function () {
    SecondSection.init();
});
