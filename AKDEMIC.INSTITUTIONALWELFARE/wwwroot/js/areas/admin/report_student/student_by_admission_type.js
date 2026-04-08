var index = function () {

    var datatable = {
        studentsByModality: {
            object: null,
            options: {
                ajax: {
                    url: '/reporte/estudiantes/get-por-modalidad',
                    type: "GET",
                    data: function (data) {
                        data.careerId = $("#careerId").val();
                        data.admissionTypeId = $("#admissionTypeId").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Código de alumno"
                    },
                    {
                        data: "fullName",
                        title: "Nombre completo"
                    },
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "admissionTerm",
                        title: "Periodo de Ingreso"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad de ingreso"
                    },
                    {
                        data: "career.name",
                        title: "Escuela profesional"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var careerId = $("#careerId").val();
                            var admissionType = $("#admissionTypeId").val();

                            var url = `/reporte/estudiantes/por-modalidad-excel?`;
                            if (careerId != null && careerId != "" && careerId != 'Todos' ) {
                                url += `careerId=${careerId}`;
                            }

                            if (admissionType != null && admissionType != "" && admissionType != 'Todos') {
                                url += `&admissionTypeId=${admissionType}`;
                            }

                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                datatable.studentsByModality.object.ajax.reload();
            },
            init: function () {
                datatable.studentsByModality.object = $("#datatable").DataTable(datatable.studentsByModality.options);
            },
        },
        init: function () {
            datatable.studentsByModality.init();
        }
    }

    var select = {
        modality: {
            load: function () {
                $.ajax({
                    url: `/admissionTypes/get`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#admissionTypeId").select2({
                            data: e.items,
                            placeholder : "Seleccionar modalidad de admisión"
                        })
                    })
            },
            events: {
                onChange: function () {
                    $("#admissionTypeId").on("change", function () {
                        datatable.studentsByModality.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                select.modality.load();
                select.modality.events.init();
            }
        },
        career: {
            load: function () {
                $.ajax({
                    url: `/carreras/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#careerId").select2({
                            data: e.items,
                            placeholder: "Seleccionar escuela profesional"
                        })
                    })
            },
            events: {
                onChange: function () {
                    $("#careerId").on("change", function () {
                        datatable.studentsByModality.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                select.career.load();
                select.career.events.init();
            }
        },
        init: function () {
            select.modality.init();
            select.career.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.studentsByModality.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});