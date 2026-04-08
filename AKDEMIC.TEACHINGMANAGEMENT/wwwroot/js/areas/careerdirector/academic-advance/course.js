var course = function () {
    var courseDatatable = null;

    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/coordinador-academico/avance-academico/courses/get".proto().parseURL()
                }
            },
            pageSize: 10,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        columns: [
            {
                field: "code",
                title: "Código",
                width: 120
            },
            {
                field: "name",
                title: "Nombre"            },
            {
                field: "areaCareer",
                title: "Escuela Profesional"            },
            {
                field: "type",
                title: "Tipo",
                width: 180
            },
            {
                field: "options",
                title: "Opciones",
                width: 150,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = '<button data-id="' +
                            row.ctid +
                            '" class="btn btn-brand btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><span><i class="la la-cog"></i><span>Detalle</span></span></button>';
                    return tmp;
                }
            }
        ]
    };

    var events = {
        init: function () {
            courseDatatable.on("click", ".btn-detail", function () {
                var aux = $(this);
                var id = aux.data("id");
                location.href = `/coordinador-academico/avance-academico/course/${id}/sections`.proto().parseURL();
            });
        }
    };

    var select = {
        init: function () {
            this.career.init();
            this.type.init();
        },
        career: {
            init: function () {
                $.ajax({
                    url: "/coordinador-academico/avance-academico/careers/get".proto().parseURL()
                }).done(function (result) {

                    $(".select2-career").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });

                    $(".select2-career").on("change", function () {
                        datatable.init();
                    });

                    $(".select2-career").trigger("change");
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: "/coordinador-academico/avance-academico/course/types".proto().parseURL()
                }).done(function (result) {

                    result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-types").select2({
                        data: result.items
                    });

                    $(".select2-types").on("change", function () {
                        datatable.init();
                    });
                });


            }
        }
    };

    var datatable = {
        init: function () {
            if (courseDatatable !== null) {
                courseDatatable.destroy();
                courseDatatable = null;
            }

            var _career = $(".select2-career").val();
            var _type = $(".select2-types").val();

            if (_career != null && _type != null) {
                options.data.source.read.url = `/coordinador-academico/avance-academico/courses/get?caid=${_career}&type=${_type}`.proto().parseURL();
            }
            else if (_career == null && _type != null)
            {
                options.data.source.read.url = `/coordinador-academico/avance-academico/courses/get?type=${_type}`.proto().parseURL();
            }
            else if (_career != null && _type == null) {
                options.data.source.read.url = `/coordinador-academico/avance-academico/courses/get?caid=${_career}`.proto().parseURL();
            }

            courseDatatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    }

    var other = {
        init: function () {
            $(".download-report").click(function () {
                var that = $(this);
                that.attr("disabled", "disabled");
                var url = "";

                var targetUrl = "/coordinador-academico/avance-academico/courses/reporte?";
                var _career = $(".select2-career").val();
                var _type = $(".select2-types").val();

                if (_career !== null) {
                    targetUrl += `caid=${_career}&`;
                }
                if (_type !== null) {
                    targetUrl += `type=${_type}&`;
                }

                url = targetUrl;
                $.fileDownload(url,
                    {
                        httpMethod: 'GET',
                        successCallback: function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            that.removeAttr("disabled");
                        }
                    }
                ).done(function () {
                    console.log("entro");
                    that.removeAttr("disabled");
                })
                    .fail(function () { alert('File download failed!'); })
                    .always(function () {
                        that.removeAttr("disabled");
                    });
            });
        }
    };

    return {
        init: function () {
            select.init();
            other.init();
        }
    }
}();

$(function () {
    course.init();
});