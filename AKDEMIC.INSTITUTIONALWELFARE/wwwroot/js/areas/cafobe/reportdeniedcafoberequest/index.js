var InitApp = function () {
    var datatable = {
        cafobeRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/cafobe-por-estado-denegado/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.termId = $("#terms").val();
                        data.sex = $("#sex").val();
                        data.facultyId = $("#faculties").val();
                        data.type = $("#type").val();
                        data.status = $("#status").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Sexo",
                        data: "sexText"
                    },
                    {
                        title: "Periodo Académico",
                        data: "termName"
                    },
                    {
                        title: "Facultad",
                        data: "facultyName"
                    },
                    {
                        title: "Tipo",
                        data: "typeText"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.status == 0) {
                                template += `<span class="m-badge m-badge--primary m-badge--wide">${data.statusText}</span>`
                            } else if (data.status == 1) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">${data.statusText}</span>`
                            } else if (data.status == 2) {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">${data.statusText}</span>`
                            } else if (data.status == 3) {
                                template += `<span class="m-badge m-badge--warning m-badge--wide">${data.statusText}</span>`
                            } else {
                                template += `<span class="m-badge m-badge--secondary m-badge--wide">${data.statusText}</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Observación",
                        data: "observation"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var tmp = "";
                            tmp += `<button data-id="${data.id}" data-type="${data.type}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit"  title="Editar"><i class="la la-edit"></i></button> `;
                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var termId = $("#terms").val();
                            var sex = $("#sex").val();
                            var facultyId = $("#faculties").val();
                            var type = $("#type").val();

                            var url = `/reporte/cafobe-por-estado-denegado/excel?termId=${termId}&sex=${sex}&facultyId=${facultyId}&type=${type}`;

                            window.open(url, "_blank");
                        }
                    },
                    {
                        text: "PDF",
                        action: function () {
                            var termId = $("#terms").val();
                            var sex = $("#sex").val();
                            var facultyId = $("#faculties").val();
                            var type = $("#type").val();

                            var url = `/reporte/cafobe-por-estado-denegado/getPDF?termId=${termId}&sex=${sex}&facultyId=${facultyId}&type=${type}`;

                            window.open(url, "_blank");
                        }
                    }


                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data('id');
                    var type = $(this).data('type');

                    switch (type) {
                        case 1: console.log(type);
                            location.href = `/reporte/cafobe-por-estado-denegado/alto-rendimiento/${id}`.proto().parseURL();
                            break;
                        case 2: location.href = `/reporte/cafobe-por-estado-denegado/maternidad/${id}`.proto().parseURL();
                            break;

                        case 3: location.href = `/reporte/cafobe-por-estado-denegado/salud/${id}`.proto().parseURL();
                            break;

                        case 4: location.href = `/reporte/cafobe-por-estado-denegado/defuncion/${id}`.proto().parseURL();
                            break;

                        case 5: location.href = `/reporte/cafobe-por-estado-denegado/oftalmologico/${id}`.proto().parseURL();
                            break;
                        case 6: location.href = `/reporte/cafobe-por-estado-denegado/estimulo/${id}`.proto().parseURL();
                            break;
                    }
                });

                //$("#data-table").on('click', '.btn-delete', function () {
                //    var id = $(this).data("id");
                //    modal.delete(id);
                //});
            }
        },
        init: function () {
            this.cafobeRequest.init();
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.cafobeRequest.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.types.init();
            this.sexs.init();
        },
        types: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#type").select2();
            },
            events: function () {
                $("#type").on("change", function () {
                    datatable.cafobeRequest.reload();
                });
            }
        },
        sexs: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#sex").select2();
            },
            events: function () {
                $("#sex").on("change", function () {
                    datatable.cafobeRequest.reload();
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
                    url: ("/periodos/get/v2").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items,
                    });

                });
            },
            events: function () {
                $("#terms").on("change", function () {
                    datatable.cafobeRequest.reload();
                });
            }
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#faculties").select2({
                        data: result.items,
                    });

                });
            },
            events: function () {
                $("#faculties").on("change", function () {
                    datatable.cafobeRequest.reload();
                });
            }
        }
    };



    return {
        init: function () {
            datatable.init();
            search.init();
            select.init();
        },
        reloadTable: function () {
            datatable.cafobeRequest.reload();
        }
    }
}();

$(function () {
    InitApp.init();
})