var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/reporte/cumplimiento-aforo/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.careerId = $("#career_select").val();
                        data.capacity = $("#capacity").val();
                    }
                },
                columns: [
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "code",
                        title: "Sección"
                    },
                    {
                        data: "students",
                        title: "Aforo",
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/cumplimiento-aforo/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        careerId: $("#career_select").val(),
                                        capacity: $("#capacity").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                }
                else this.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }
                });
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        init: function () {
            select.term.init();
            select.career.init();
        }
    };

    var events = {
        init: function () {
            //$("#search").doneTyping(function () {
            //    datatable.students.load();
            //});

            $("#btn-apply").on('click', function () {
                var termId = $("#term_select").val();
                var capacity = $("#capacity").val();

                if (termId == null || capacity <= 0) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                    datatable.students.reload();
                }
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});