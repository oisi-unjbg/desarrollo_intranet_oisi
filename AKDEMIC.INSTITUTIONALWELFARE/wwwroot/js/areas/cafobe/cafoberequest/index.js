var InitApp = function () {
    var datatable = {
        cafobeRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/cafobe/apoyo-economico/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.termId = $("#terms").val();
                        data.careerId = $("#careers").val();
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
                        title: "Periodo Académico",
                        data: "termName"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "careerName"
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

                            if (data.status == 1) {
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
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Delete
                            template += `<button type="button" `;
                            template += "class='btn btn-info btn-view ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-eye'></i></button>";
                            return template;
                        }
                    }
                ],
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
                $("#data-table").on('click', '.btn-view', function () {
                    var id = $(this).data("id");
                    modal.cafobeRequest.show();
                    modal.cafobeRequest.load(id);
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
            this.careers.init();
            this.types.init();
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
                    datatable.cafobeRequest.reload();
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
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items,
                    });

                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.cafobeRequest.reload();
                });
            }
        }
    };

    var modal = {
        cafobeRequest: {
            show: function () {
                $("#cafoberequest-requirements-modal").modal("toggle");
            },
            load: function (id) {
                mApp.block("#cafoberequest-requirements-modal .modal-content");
                $.ajax({
                    url: `/cafobe/apoyo-economico/${id}/tipo/requerimientos`.proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#modal-data").html(data);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#cafoberequest-requirements-modal .modal-content");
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