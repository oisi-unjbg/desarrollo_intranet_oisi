var index = function () {


    var form = {
        byFilter: {
            object : $("#")
            }    
    }

    var select2 = {
        dependency: {
            init: function () {
                $.ajax({
                    url: "/dependencias-por-usuario/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $(".dependency-select").select2({
                            data: e.items,
                            placeholder: "Seleccionar dependencia"
                        })
                    })
            }
        },
        documentType: {
            init: function () {
                $.ajax({
                    url: "/tipos-documento-select",
                    type: "GET"
                })
                    .done(function (e) {
                        $(".document-type-select").select2({
                            data: e,
                            placeholder: "Seleccionar tipo de documento"
                        })
                    })
            }
        },
        init: function () {
            this.dependency.init();
            this.documentType.init();
        }
    }

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(() => {
    index.init();
});