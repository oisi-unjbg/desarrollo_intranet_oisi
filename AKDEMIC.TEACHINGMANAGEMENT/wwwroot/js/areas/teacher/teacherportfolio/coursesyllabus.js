var index = function () {

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.syllabus.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos-portafolio/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_term").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo académico"
                        });


                        $("#select_term").on("change", function () {
                            datatable.syllabus.reload();
                        })

                        if (e.selected != null) {
                            $("#select_term").val(e.selected).trigger("change");
                        }
                    })
            },
            init: function () {
                select.term.load();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    var datatable = {
        syllabus: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/silabos/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#select_term").val();
                        data.search = $("#search").val();
                        data.teacherId = $("#TeacherId").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false
                    },
                    {
                        data: "presentationDate",
                        title: "Fec. Presentaciónn",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/documentos/${row.url}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.syllabus.object == null) {
                    datatable.syllabus.object = $("#syllabus_datatable").DataTable(datatable.syllabus.options);
                } else {
                    datatable.syllabus.object.ajax.reload();
                }
            },
            init: function () {

            }
        },
        init: function () {
            datatable.syllabus.init();
        }
    }

    return {
        init: function () {
            select.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});