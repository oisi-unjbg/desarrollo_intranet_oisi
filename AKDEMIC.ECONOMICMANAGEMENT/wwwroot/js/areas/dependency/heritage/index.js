var index = function () {

    var datatable = {
        heritage: {
            object: null,
            options: {
                ajax: {
                    url: "/dependencia/patrimonio/get",
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "dependency",
                        title: "Dependencia"
                    },
                    {
                        data: "code",
                        title : "Código"
                    },
                    {
                        data: "description",
                        title : "Descripción"
                    },
                    {
                        data: "pecosaCode",
                        title : "Cod. Pecosa"
                    },
                    {
                        data: "quantity",
                        title : "Cantidad"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-dependencyid="${row.dependencyId}" data-catalogitemid="${row.catalogItemId}" class="btn btn-edit btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Editar</span></span></button>`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Reporte de Patrimonio",
                        action: function () {
                            var url = `/dependencia/patrimonio/get-excel`
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                datatable.heritage.object.ajax.reload();
            },
            events: {
                onEdit: function () {
                    $("#data-table").on("click", ".btn-edit", function () {
                        var dependencyId = $(this).data("dependencyid");
                        var catalogItemId = $(this).data("catalogitemid");

                        modal.heritage.edit.events.onShow(dependencyId, catalogItemId);
                    });
                },
                init: function () {
                    this.onEdit();
                }
            },
            init: function () {
                datatable.heritage.object = $("#data-table").DataTable(datatable.heritage.options);
                datatable.heritage.events.init();
            }
        },
        init: function () {
            datatable.heritage.init();
        }
    }

    var modal = {
        heritage: {
            edit: {
                object: $("#edit_heritage_modal"),
                events: {
                    onShow: function (dependencyId, catalogItemId) {
                        modal.heritage.edit.object.modal("show");
                        modal.heritage.edit.object.find(":input").attr("disabled", true);
                        $.ajax({
                            url: `/dependencia/patrimonio/get-detalle?dependencyId=${dependencyId}&catalogItemId=${catalogItemId}`,
                            type: "GET"
                        })
                            .done(function (e) {
                                modal.heritage.edit.object.find("[name='CatalogItemId']").val(catalogItemId);
                                modal.heritage.edit.object.find("[name='DependencyId']").val(dependencyId);

                                modal.heritage.edit.object.find("[name='dependency']").val(e.dependency);
                                modal.heritage.edit.object.find("[name='item']").val(e.item);
                                modal.heritage.edit.object.find("[name='quantity']").val(e.quantity);
                                modal.heritage.edit.object.find("[name='PecosaCode']").val(e.pecosaCode);
                                modal.heritage.edit.object.find("[name='Ubication']").val(e.ubication);
                                modal.heritage.edit.object.find("[name='Code']").val(e.code);

                                modal.heritage.edit.object.find(":input").attr("disabled",false);

                                modal.heritage.edit.object.find("[name='dependency']").attr("disabled", true);
                                modal.heritage.edit.object.find("[name='item']").attr("disabled", true);
                                modal.heritage.edit.object.find("[name='quantity']").attr("disabled", true);
                            });
                    }
                },
                form: {
                    object: $("#edit_heritage_form").validate({
                        submitHandler: function (formElement, e) {
                            var formData = new FormData(formElement);
                            modal.heritage.edit.object.find(":input").attr("disabled", true);

                            $.ajax({
                                url: "/dependencia/patrimonio/editar",
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (data) {
                                    modal.heritage.edit.object.modal("hide");
                                    datatable.heritage.reload();

                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Patrimonio editado satisfactoriamente.",
                                        confirmButtonText: "Aceptar"
                                    });
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                })
                                .always(function () {
                                    modal.heritage.edit.object.find(":input").attr("disabled", false);
                                });
                        }
                    })
                }
            }
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.heritage.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})