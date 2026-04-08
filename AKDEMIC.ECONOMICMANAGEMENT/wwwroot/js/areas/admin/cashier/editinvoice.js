var InitApp = function () {

    var select = {
        concept: {
            init: function () {
                $(".concept-select").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        delay: 1000,
                        url: "/conceptos/plan/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data) {
                            return {
                                results:
                                    $.map(data.items, function (item) {
                                        return {
                                            text: item.text,
                                            id: item.id
                                        }
                                    })
                            }
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        }
    };

    var form = {
        sale: {
            init: function () {
                $("#invoice-form").validate({
                    submitHandler: function (e) {
                        $(".btn-submit").addLoader();
                        mApp.block($("#invoice-form"), {});

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function (data) {
                            swal({
                                title: '&Eacute;XITO',
                                text: "Documento actualizado satisfactoriamente.",
                                type: 'success',
                                confirmButtonClass: 'btn btn-secondary',
                                cancelButtonClass: 'btn btn-success',
                                showCancelButton: true,
                                cancelButtonText: "Cerrar",
                                confirmButtonText: "Visualizar PDF",
                                allowOutsideClick: false,
                                allowEscapeKey: false,
                                preConfirm: function () {
                                    return new Promise(function () {
                                        window.open("/pagos/recibo/generar-pdf?id=" + data, "_blank");
                                        $(".swal2-actions button").removeAttr("disabled");
                                    });
                                }
                            })
                                .then(() => {
                                    window.location.href = `/admin/cajeros/${$("#userId").val()}/historial/get-cajas/detalle/${$("#pettyCashId").val()}`;
                                });

                        }).fail(function () {
                            toastr.error("Ocurrió un problema en el servidor", _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock($("#invoice-form"));
                            $(".btn-submit").removeLoader();
                        });
                    }
                });
            } 
        }
    };

    return {
        init: function () {
            select.concept.init();
            form.sale.init();
        }
    };
}();

$(function () {
    InitApp.init();
});