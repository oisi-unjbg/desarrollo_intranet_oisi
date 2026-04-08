var index = function () {

    var datatable = {

    };

    var select = {
        dependency: {
            load: function () {
                $.ajax({
                    url: "/dependencias/get",
                    type: "GET"
                })
                    .done(function (data) {
                        $(".dependency-select").select2({
                            data: data.items,
                            placeholder: "Seleccionar dependencia"
                        });
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.dependency.init();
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