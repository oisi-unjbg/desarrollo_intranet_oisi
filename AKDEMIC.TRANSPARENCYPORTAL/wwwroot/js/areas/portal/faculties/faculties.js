var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                dom: '<"top"i>rt<"bottom"flp><"clear">',
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "Mostrar _MENU_ registros por página",
                    "infoEmpty": "No se encontraron registros",
                    "zeroRecords": "No se encontraron registros",
                    "info": "Mostrando la página _PAGE_ de _PAGES_ - Se encontraron _TOTAL_ registros",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": "Siguiente",
                        "previous": "Anterior",
                        "first": "Inicial",
                        "last": "Final"
                    }
                },
                serverSide: false,
                filter: false,
                lengthChange: false,
                ordering: false,
                bPaginate: false,
                info: false,
                ajax: {
                    url: `/facultades/listado/alumnado`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term-select").val();
                    },
                    complete: function (e) {
                        var result = JSON.parse(e.responseText);
                        var total = 0;
                        $.each(result.data, function (i, v) {
                            total += v.total; 
                        });

                        $("#total_students").removeClass("d-none");
                        $("#total_students").text(`Total Matriculados : ${total}`);
                    }
                },
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad",
                        className: "bg-white"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional",
                        className: "bg-white"
                    },
                    {
                        data: "academicProgram",
                        title: "Programa / Especialidad"
                    },
                    {
                        data: "total",
                        title: "Nro. matriculados"
                    }
                ],
                rowsGroup: [
                    0, 1
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#student-table").DataTable(this.options);
                //this.object.rowsgroup.update();
            },
            reload: function () {
                this.object.ajax.reload();

            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/facultades/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term-select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term-select").val(data.selected);
                        $("#term-select").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#term-select").on("change", function (e) {
                        datatable.students.reload();
                    });
                });
            }
        },
        init: function () {
            this.term.init();
        }
    }

    return {
        init: function () {
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
});