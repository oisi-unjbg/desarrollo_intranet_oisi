var InitApp = function () {
    var datatable = {
        cafobeRequestDetail: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/cafobe-rendicion-de-cuenta/datatable/get".proto().parseURL(),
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
                        title: "Archivo",
                        data: null,
                        render: function (row) {
                            var tpm = `<a href="/archivos/${row.fileUrl}" target='_blank' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                            return tpm;
                        }
                    },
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
                            var status = $("#status").val();

                            var url = `/reporte/cafobe-rendicion-de-cuenta/excel?termId=${termId}&sex=${sex}&facultyId=${facultyId}&type=${type}&status=${status}`;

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
                            var status = $("#status").val();

                            var url = `/reporte/cafobe-rendicion-de-cuenta/getPDF?termId=${termId}&sex=${sex}&facultyId=${facultyId}&type=${type}&status=${status}`;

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

            },
        },
        init: function () {
            this.cafobeRequestDetail.init();
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.cafobeRequestDetail.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.types.init();
            this.sexs.init();
            this.status.init();
        },
        status: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#status").select2();
            },
            events: function () {
                $("#status").on("change", function () {
                    datatable.cafobeRequestDetail.reload();
                });
            }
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
                    datatable.cafobeRequestDetail.reload();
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
                    datatable.cafobeRequestDetail.reload();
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
                    datatable.cafobeRequestDetail.reload();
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
                    datatable.cafobeRequestDetail.reload();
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
            datatable.cafobeRequestDetail.reload();
        }
    }
}();

$(function () {
    InitApp.init();
})