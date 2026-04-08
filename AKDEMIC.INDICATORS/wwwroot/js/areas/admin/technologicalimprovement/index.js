var index = function () {

    var chart = {
        load: function () {
            var processes = $("#processes_select").val();
            var years = $("#years_select").val();

            console.log(years);
            console.log(processes);

        }
    }

    var select = {
        init: function () {
            $("#processes_select").select2({
                ajax: {
                    url: "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos/select",
                    delay: 300
                },
                placeholder: 'Seleccione Proceso',
                allowClear: true
            });

            $("#years_select").select2();


            $("#processes_select").on("change", function () {
                chart.load();
            })

            $("#years_select").on("change", function () {
                chart.load();
            })
        }
    }

    return {
        init: function () {
            select.init();
        }
    }
}();

$(() => {
    index.init();
});