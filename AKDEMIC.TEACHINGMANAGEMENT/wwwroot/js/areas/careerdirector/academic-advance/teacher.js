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
                    url: "/coordinador-academico/avance-academico/teachers/get".proto().parseURL()
                }
            },
            pageSize: 50
            //saveState: {
            //    cookie: true,
            //    webstorage: true
            //}
        },
        columns: [
            {
                field: "code",
                title: "Usuario"
            },
            {
                field: "name",
                title: "Nombres"
            },
            {
                field: "faculty",
                title: "Facultad"
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                searchable: false,
                template: function (row) {
                    var tmp = '<button data-id="' +
                            row.userId +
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
                location.href = `/coordinador-academico/avance-academico/teacher/${id}/sections`.proto().parseURL();
            });
        }
    };

    var select = {
        init: function () {
            this.faculty.init();
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/coordinador-academico/avance-academico/faculties/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculty").select2({
                        data: result.items
                    }).on("change", function () {
                        datatable.init();
                    });

                    $(".select2-faculty").val(null).trigger("change");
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

            var _faculty = $(".select2-faculty").val();

            if (_faculty != null) {
                options.data.source.read.url = `/coordinador-academico/avance-academico/teachers/get?fid=${_faculty}`.proto().parseURL();
            }

            courseDatatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    };

    var other = {
        init: function () {
            $(".download-report").click(function () {
                var that = $(this);
                that.attr("disabled", "disabled");
                var url = "";
                var _faculty = $(".select2-faculty").val();

                if (_faculty != null) {
                    url = `/coordinador-academico/avance-academico/teachers/reporte?fid=${_faculty}`.proto().parseURL();
                } else {
                    url = `/coordinador-academico/avance-academico/teachers/reporte`.proto().parseURL();
                }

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
    };
}();

$(function () {
    course.init();
});