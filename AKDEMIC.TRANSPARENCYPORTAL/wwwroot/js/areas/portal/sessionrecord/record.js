var index = function () {

    var datatable = {
        files: {
            object: null,
            options: {
                ajax: {
                    url: "/actas-sesion/get-files",
                    type: "GET",
                    data: function (data) {
                        data.sessionRecordId = $("#Id").val();
                        data.facultyId = $("#faculty_select").val();
                        data.startDate = $("#date_start").val();
                        data.endDate = $("#date_end").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Archivo",
                        orderable: false
                    },
                    {
                        data: "date",
                        title: "Fecha",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (e) {
                            var tpm = "";
                            if (e.isLink) {
                                tpm += `<a href="${e.url}" class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only"><i class="la la-file-pdf-o"></i></a>`;
                            } else {
                                tpm += `<a href="/documentos/${e.url}" class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only"><i class="la la-download"></i></a>`;
                            }
                            return tpm;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "faculty"
                },
            },
            reload: function () {
                datatable.files.object.ajax.reload();
            },
            init: function () {
                datatable.files.object = $("#datatables_files").DataTable(datatable.files.options);
            }
        },
        init: function () {
            datatable.files.init();
        }
    }

    var datepicker = {
        init: function () {
            $("#date_start").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#date_end").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#date_start").on("change", function () {
                datatable.files.reload();
            });

            $("#date_end").on("change", function () {
                datatable.files.reload();
            });
        }
    }

    var events = {
        onChange: function () {
            $("#search").donetyping(function () {
                datatable.files.reload();
            });
        },
        init: function () {
            this.onChange();
        }
    }

    var select = {
        faculty: {
            load: function () {
                $.ajax({
                    url: "/facultades/get",
                    type: "GET"
                })
                    .done(function (e) {
                        e.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                        $("#faculty_select").select2({
                            placeholder: "Seleccionar facultad...",
                            data: e
                        });
                    })
            },
            events: {
                onChange: function () {
                    $("#faculty_select").on("change", function () {
                        datatable.files.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select.faculty.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            datepicker.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});