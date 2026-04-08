var InitApp = function () {
    var datatable = {
        tutors: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/coordinador-facultad/tutores/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#termId").val();
                        data.careerId = $("#careerId").val();
                        data.type = $("#type").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Foto",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            if (row.picture)
                                tmp += `<img src="/imagenes/${row.picture}" width="50px" />`;
                            else
                                tmp += `<img src="/images/demo/user.png" width="50px" />`;
                            return tmp;
                        }
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/coordinador-facultad/tutores/${data.userId}/detalle`.proto().parseURL();
                            //Detalle
                            template += `<a class='btn btn-accent m-btn btn-sm  m-btn--icon-only' href='${detailUrl}' `;
                            template += `<span><i class="la la-eye"></i><span>Detalle</span></span></a> `;
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            },
        },
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutors.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.careers.init();
            this.terms.init();
            this.type.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/api/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careerId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#careerId").on("change", function () {
                    datatable.tutors.reload();
                });
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#termId").select2({
                        data: result.items,
                    });

                    if (result.selected !== null) $("#termId").val(result.selected).trigger("change");
                });
            },
            events: function () {
                $("#termId").on("change", function () {
                    datatable.tutors.reload();
                });
            }
        },
        type: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#type").select2();
            },
            events: function () {
                $("#type").on("change", function () {
                    datatable.tutors.reload();
                });
            }
        }
    };
    return {
        init: function () {
            search.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})