var course = function () {
    var courseDatatable = null;

    var options = {
        ajax: {
            url: "/admin/avance-academico/courses/get/datatable",
            type: "GET",
            data: function (data) {
                data.careerId = $(".select2-career").val();
                data.termId = $(".select2-terms").val();
                data.search = $("#search").val();
            }
        },
        columns: [
            {
                data: "code",
                title : "Código"
            },
            {
                data: "name",
                title : "Nombre"
            },
            {
                data: "career",
                title : "Escuela Profesional"
            },
            {
                data: null,
                title: "Opciones",
                render: function (row) {
                    var tmp = '<button data-id="' +
                        row.id +
                        '" class="btn btn-brand btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><span><i class="la la-cog"></i><span>Detalle</span></span></button>';
                    return tmp;
                }
            }
        ]
    }

    var events = {
        init: function () {
            courseDatatable.on("click", ".btn-detail", function () {
                var aux = $(this);
                var id = aux.data("id");
                location.href = `/admin/avance-academico/course/${id}/sections`.proto().parseURL();
            });
        }
    };

    var select = {
        init: function () {
            this.career.init();
            this.type.init();
            this.term.init();
        },
        career: {
            init: function () {
                $.ajax({
                    url: (`/admin/avance-academico/careers/get`).proto().parseURL()
                }).done(function (data) {
                    $(".select2-career").empty();
                    $(".select2-career").select2({
                        placeholder: "Seleccione una carrera",
                        data: data.items,
                        disabled: false
                    });

                    $(".select2-career").val(null).trigger("change");

                    select.career.events();
                });

            },
            events: function () {
                $(".select2-career").on("change", function () {
                    datatable.init();
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: "/admin/avance-academico/course/types".proto().parseURL()
                }).done(function (result) {
                    $(".select2-types").select2({
                        data: result.items
                    }).on("change", function () {
                        datatable.init();
                    });

                    $(".select2-types").val(null).trigger("change");
                });
            }
        },
        term: {
            init: function () {
                $.ajax({
                    url: (`/periodos/get`).proto().parseURL()
                }).done(function (data) {
                    $(".select2-terms").select2({
                        placeholder: "Seleccione un periodo académico",
                        data: data.items,
                        disabled: false
                    });

                    select.term.events();

                    $(".select2-terms").val(data.selected).trigger("change");

                });

            },
            events: function () {
                $(".select2-terms").on("change", function () {
                    datatable.init();
                });
            }
        }
    }

    var datatable = {
        init: function () {
            if (courseDatatable !== null) {
                courseDatatable.ajax.reload();
            } else {
                courseDatatable = $("#data-table").DataTable(options);
                events.init();
            }
        }
    }

    var other = {
        init: function () {
            $(".download-report").click(function () {
                var that = $(this);
                that.attr("disabled", "disabled");
                var url = "";

                var targetUrl = "/admin/avance-academico/courses/reporte?";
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
                        console.log("always");
                    });
            });

            $("#search").doneTyping(function () {
                datatable.init();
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