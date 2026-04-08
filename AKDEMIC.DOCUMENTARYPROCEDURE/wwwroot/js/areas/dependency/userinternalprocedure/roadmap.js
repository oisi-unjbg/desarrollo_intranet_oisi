var roadmapUrlSimple = "hojaruta/get";
var roadmapUrlAdvance = "hojaruta/avanzado/get";
var broadmapLevelAdv = false;
var roadmap = function () {
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: (`/dependencia/tramites/internos/usuarios/hojaruta/get?id=${id}`).proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "from",
                title: "Remite",
                template: function (row) {
                    //if (row.from != null && row.from != undefined)
                    //    return `${row.from} - ${row.fromdependency}`;
                    //else
                    return `${row.fromdependency}`;

                }
            },
               {
                   field: "to",
                   title: "Para",
                   template: function (row) {
                       //if (row.to != null && row.to != undefined)
                       //    return `${row.to} - ${row.todependency}`;
                       //else
                       return `${row.todependency}`;

                   }
               },
            {
                field: "documenttype",
                title: "Tipo de Documento"
            }, {
                field: "date",
                title: "Fecha Envío"
            },
            {
                field: "observation",
                title: "Observación"
            },
            {
                field: "status",
                title: "Estado"
            }
        ]
    }

    var loadDatatable = function () {
        var did = $("#dependency-filter").val();
        var sd = $("#StartStringDate").val();
        var ed = $("#EndStringDate").val();
        var url = (broadmapLevelAdv ? `/dependencia/tramites/internos/usuarios/${roadmapUrlAdvance}?id=${id}&did=${did}&sd=${sd}&ed=${ed}` : `/dependencia/tramites/internos/usuarios/${roadmapUrlSimple}?id=${id}&did=${did}&sd=${sd}&ed=${ed}`);
        options.data.source.read.url = (url).proto().parseURL()
        if (datatable !== undefined)
            datatable.destroy();
        datatable = $("#roadmap-datatable").mDatatable(options);

        printexcel.roadexcel.init();
    };
    var events = {
        init: function () {
            $(".btn-roadlevel").on("click",
            function () {
                if (broadmapLevelAdv){
                    broadmapLevelAdv = false;
                    $(this).text("Busqueda Avanzada");
                } else {
                    broadmapLevelAdv = true;
                    $(this).text("Busqueda Simple");
                }
                loadDatatable();
                });
        }
    }


    var printexcel = {
        roadexcel: {
            init: function () {
                var did = $("#dependency-filter").val();
                var sd = $("#StartStringDate").val();
                var ed = $("#EndStringDate").val();
                var url = (broadmapLevelAdv ? `/dependencia/tramites/internos/usuarios/${roadmapUrlAdvance}/excel?id=${id}&did=${did}&sd=${sd}&ed=${ed}` : `/dependencia/tramites/internos/usuarios/${roadmapUrlSimple}/excel?id=${id}&did=${did}&sd=${sd}&ed=${ed}`);
                $("#excel-road").attr('href', url.proto().parseURL());
            }
        },
    }

    return {
        init: function () {
            loadDatatable();
            events.init();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

var filters = function () {
    var roadmapFilter = function () {
            $.when(
              $.ajax({
                  url: "/dependencias/get".proto().parseURL()
              })).then(function (data1) {
                  $("#dependency-filter").select2({
                      placeholder: "Seleccione una dependencia",
                      minimumResultsForSearch: 0,
                      data: data1.items
                  });
                  $("#dependency-filter").on("change",
                    function (e) {
                        roadmap.init();
                    });
              });
            $(".datepicker-input").datepicker({
                minDate: 0,
                clearBtn: true,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).on("change", function () {
                roadmap.init();
            });;
    };
    return {
        init: function () {
            roadmapFilter();
        }
    }
}();
$(function () {
    roadmap.init();
    filters.init();
});