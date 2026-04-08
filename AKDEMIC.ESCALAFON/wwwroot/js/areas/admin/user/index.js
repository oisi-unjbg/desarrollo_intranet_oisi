var InitApp = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/usuarios/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.state = $("#state").val();
                        data.userType = $("#userType").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Régimen",
                        data: "regimen"
                    },
                    {
                        title: "Condición",
                        data: "condition"
                    },
                    {
                        title: "Situación",
                        data: "category"
                    },
                    {
                        title: "Cod. Archivador",
                        data: "physicalFilerCode"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.status == "Activo") {
                                return `<span class="text-success">Activo</span>`
                            }
                            else if (data.status == "Activo-Temporal") {
                                return `<span class="text-warning">Activo-Temporal</span>`
                            }
                            else if (data.status == "Inactivo") {
                                return `<span class="text-danger">Inactivo</span>`
                            }
                            else {
                                return `<span></span>`
                            }
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var detailUrl = `/admin/usuarios/${data.id}/detalle`.proto().parseURL();
                            var editUrl = `/admin/usuarios/${data.id}/editar`.proto().parseURL();
                            //Detalle
                            var template = ``;
                            template += `<a href="${detailUrl}"  `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-eye'></i></a> ";
                            //Editar
                            template += `<a href="${editUrl}"  `;
                            template += "class='btn btn-primary ";
                            template += "m-btn btn-sm m-btn--icon' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-edit'></i></a> ";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.users.init();
        }
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
            });
        }
    };

    var reportExcel = {
        init: function () {
            this.userTemplate.init();
        },
        userTemplate: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".download-report").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/jobs/usuarios-lista/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data:{
                            search : $("#search").val(),
                            state : $("#state").val()
                        },
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };

    var select2 = {
        init: function () {
            this.user_states.init();
            this.user_type.init();
        },
        user_states: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/usuario-estados/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#state").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#state").on("change", function () {
                    datatable.users.reload();
                });
            }
        },
        user_type: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/tipos-de-usuario/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#userType").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#userType").on("change", function () {
                    datatable.users.reload();
                });
            }
        }
    };
    return {
        init: function () {
            inputs.init();
            select2.init();
            datatable.init();
            reportExcel.init();
        }
    };
}();


$(function() {
    InitApp.init();
});
