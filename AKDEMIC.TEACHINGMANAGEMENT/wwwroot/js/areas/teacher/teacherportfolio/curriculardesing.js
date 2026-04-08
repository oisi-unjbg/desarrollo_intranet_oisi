var index = function () {

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.curriculum.reload();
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
                            datatable.curriculum.reload();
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
        curriculum: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/diseño-curricular/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#select_term").val();
                        data.search = $("#search").val();
                        data.teacherId = $("#TeacherId").val();
                    }
                },
                columns: [
                    {
                        data: "career",
                        title: "Escuela profesional",
                        orderable: false
                    },
                    {
                        data: "code",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/documentos/${row.file}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.curriculum.object == null) {
                    datatable.curriculum.object = $("#curricular_desing_datatable").DataTable(datatable.curriculum.options);
                } else {
                    datatable.curriculum.object.ajax.reload();
                }


            },
            init: function () {
                //datatable.curriculum.object = $("#curricular_desing_datatable").DataTable(datatable.curriculum.options);
            }
        },
        init: function () {
            datatable.curriculum.init();
        }
    }

    return {
        init: function () {
            select.init();
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});