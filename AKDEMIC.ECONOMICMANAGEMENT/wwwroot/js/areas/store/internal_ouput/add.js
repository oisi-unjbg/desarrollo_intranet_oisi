var add = function () {

    var form = {
        object: $("#main_form").validate({
            submitHandler: function (formElement, e) {
                e.preventDefault();
                var formData = new FormData(formElement);
                $("#main_form").find(":input").attr("disabled", true);

                $.ajax({
                    url: `/salida-almacen/agregar`,
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        swal({
                            type: "success",
                            title: "Registro guardado exitosamente",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/salida-almacen";
                            } 
                        })
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false,
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
                    .always(function () {
                        $("#main_form").find(":input").attr("disabled", false);
                    });
            }
        })
    };

    var select = {
        dependency: {
            load: function () {
                $.ajax({
                    url: "/centros-costo/get",
                    type : "GET"
                })
                    .done(function (e) {
                        $("#DependencyId").select2({
                            data: e.items,
                            placeeholder: null
                        }).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#DependencyId").on("change", function () {
                        select.users.clear();
                        datatable.items.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        users: {
            load: function (dependencyId) {
                $("#ToUserId").select2({
                    ajax: {
                        url: "/usuarios-centro-costo/get",
                        delay: 300,
                        data: function (params) {
                            var query = {
                                keyname: params.term,
                                dependencyId: $("#DependencyId").val(),
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    placeholder: 'Seleccione usuario',
                    allowClear: true
                });
            },
            clear: function () {
                $("#ToUserId").val(null).trigger("change");
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.dependency.init();
            select.users.init();
        }
    };

    var datatable = {
        items: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `/salida-almacen/get-items`,
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.dependencyId = $("#DependencyId").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Cod.",
                        orderable : false
                    },
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: "unitMeasurement",
                        title: "Unidad de Medida",
                        orderable: false
                    },
                    {
                        title: "Cant. Disponibles",
                        data: null,
                        orderable: false,
                        render: function (data, type, row, meta) {
                            var available = data.quantityReceived - data.heritages;
                            return available;
                        }
                    },
                    {
                        title: "Cant. a Enviar",
                        data: null,
                        orderable: false,
                        render: function (data, type, row, meta) {
                            var available = data.quantityReceived - data.heritages;
                            var tpm = "";
                            if (available <= 0) {
                                tpm += `<input class="form-control m-input" disabled></input>`;
                            } else {
                                tpm += `<input type='hidden' name='Heritages[${meta.row}].CatalogItemId' class="form-control" value='${data.id}'></input>`;
                                tpm += `<input type='number' name='Heritages[${meta.row}].Quantity' min='0' max='${available}' class="form-control" required value='0'></input>`;
                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.items.object == null) {
                    datatable.items.object = $("#data-table").DataTable(datatable.items.options);
                } else {
                    datatable.items.object.ajax.reload();
                }
            }
        }
    }

    return {
        init: function () {
            select.init();
        }
    }
}();

$(() => {
    add.init();
});