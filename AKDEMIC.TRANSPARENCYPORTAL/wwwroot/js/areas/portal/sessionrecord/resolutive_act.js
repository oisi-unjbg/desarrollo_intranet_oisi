var initApp = function () {
    var datatable = {
        acts: {
            object: null,
            options: {
                ajax: {
                    url: `/actas-sesion/actos-resolutivos-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.type = 1;
                        data.sorterId = $("#sorterId_select").val();
                        data.year = $("#year_select").val();
                        data.date = $("#date_filter").val();
                    }
                },
                columns: [
                    {
                        data: "number",
                        title: "Num."
                    },
                    {
                        data: "matter",
                        title: "Asunto"
                    },
                    {
                        data: "sorter.name",
                        title: "Clasificador"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-code="${row.proto().encode()}" type='button' class="btn-files-acts btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-file"></i><span>Archivos Adjuntos</span></span></button> `;
                            tpm += `<button data-id="${row.id}" type='button' class="btn-print-act btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-download"></i><span>Acta</span></span></button>`;
                            return tpm;
                        }
                    },
                ]
            },
            events: {
                init: function () {
                    $("#datatables_files").on("click", ".btn-files-acts", function () {
                        var data = $(this).data("code").proto().decode();
                        var html = ``;
                        html += `<ul>`;
                        for (var i = 0; i < data.documentFiles.length; i++) {
                            html += `<li><a href="/documentos/${data.documentFiles[i].urlFile}" target='_blank' class="m-link m--font-boldest m--font-primary">${data.documentFiles[i].name}</a></li>`;
                        }
                        html += `</ul>`;

                        $("#modal_files_body").html(html);


                        $("#modal_files").modal("show");
                    })

                    $("#datatables_files").on("click", ".btn-print-act", function () {
                        var id = $(this).data("id");
                        var url = `/actas-sesion/descargar-html/${id}`;
                        window.open(url, "_blank");
                    })
                }
            },
            init: function () {
                datatable.acts.object = $("#datatables_files").DataTable(datatable.acts.options);
                datatable.acts.events.init();
            },
        },
        init: function () {
            datatable.acts.init();
        }
    }

    var events = {
        init: function () {
            $("#search").donetyping(function () {
                datatable.acts.object.ajax.reload();
            });
        }
    }

    var select = {
        sorter: {
            init: function () {
                $.ajax({
                    url: `/get-clasificadores-actas`,
                    type  :"GET"
                })
                    .done(function (e) {
                        $("#sorterId_select").select2({
                            data: e,
                            placeholder: "Seleccionar clasificador...",
                            allowClear: true
                        }).val(null).trigger("change");

                        $("#sorterId_select").on("change", function () {
                            datatable.acts.object.ajax.reload();
                        })
                    })
            }
        },
        year: {
            init: function () {
                $("#year_select").select2({
                    placeholder: "Todos",
                    allowClear : true
                });

                $("#year_select").on("change", function () {
                    datatable.acts.object.ajax.reload();
                })
            }
        },
        init: function () {
            select.year.init();
            select.sorter.init();
        }
    }

    var datetime = {
        init: function () {
            $("#date_filter").datepicker();

            $("#date_filter").on("change", function () {
                datatable.acts.object.ajax.reload();
            })
        }
        }

    return {
        init: function () {
            select.init();
            events.init();
            datetime.init();
            datatable.init();
        }
    }
}();

$(() => {
    initApp.init();
});