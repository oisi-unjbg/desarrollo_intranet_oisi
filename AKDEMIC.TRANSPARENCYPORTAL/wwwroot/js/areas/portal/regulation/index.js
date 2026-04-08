var regulationTable = function () {

    var events = {
        regulations: {
            load: function () {
                mApp.block("#container_regulations", {
                    message: "Cargando información..."
                });

                $.ajax({
                    url: "/reglamento/lista",
                    type: "GET",
                    dataType: "HTML"
                }).done(function (e) {
                    $("#container_regulations").html(e);
                })
                    .always(function () {
                        mApp.unblock("#container_regulations");
                    })
            },
            init: function () {
                this.load();
            }
        },
        directives: {
            load: function () {
                mApp.block("#container_directives", {
                    message: "Cargando información..."
                });

                $.ajax({
                    url: "/reglamento/listar-directivas",
                    type: "GET",
                    dataType: "HTML"
                }).done(function (e) {
                    $("#container_directives").html(e);
                })
                    .always(function () {
                        mApp.unblock("#container_directives");
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            events.directives.init();
            events.regulations.init();
        }
    }

    return {
        init: function () {
            events.init();
        }
    }


}();

$(function () {
    regulationTable.init();
});