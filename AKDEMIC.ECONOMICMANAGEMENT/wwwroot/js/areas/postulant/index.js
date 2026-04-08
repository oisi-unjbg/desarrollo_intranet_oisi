var InitApp = function () {
    var searchInput = {
        getDebtInfo: function () {

            var dni = $("#user_dni").val();

            $.ajax({
                type: "get",
                url: `/pago-de-inscripcion/${dni}/get`
            })
                .done((data) => {
                    $("#fullname").text(data.fullname);
                    $("#career").text(data.postulantto);
                    $("#modality").text(data.modality);
                    $("#registerDate").text(data.registerdate);

                    $("#debt").text(`S/. ${parseFloat(data.debt).toFixed(2)}`);

                    $("#result-container").collapse("show");

                    $("#processpayment").data("id", data.id);
                });

        },
        validate: function () {
            $("#nodebts").addClass("d-none");
            $("#result-container").collapse("hide");

            var code = $("#user_dni").val();

            if (code === "") {
                swal("Debe ingresar un DNI", "Debe ingresar un DNI primero.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                url: `/pago-de-inscripcion/${code}/valida`.proto().parseURL(),
            })
                .done((data) => {
                    if (data === 1) {
                        swal({
                            title: 'ATENCIÓN',
                            text: "Usted no se encuentra inscrito. ¿Desea inscribirse?",
                            type: 'warning',
                            showCancelButton: true,
                            confirmButtonText: 'Si!',
                            cancelButtonText: 'Cancelar'
                        }).then((result) => {
                            if (result.value) {
                                window.location.href = "https://www.google.com/url?q=http://unica-matricula.azurewebsites.net/postulantes/inscripcion&sa=D&source=hangouts&ust=1541782170051000&usg=AFQjCNG6d1ZcQ_lH-CN90GiSL18_cU-NFA";
                            }
                            })
                        return;
                    }
                    else if (data === 2) {
                        $("#nodebts").removeClass("d-none");
                        return;
                    }

                    searchInput.getDebtInfo();

                })
                .fail((jqXhr) => {
                    $("#nodebts").removeClass("d-none");
                })
                .always(() => {
                    mApp.unblockPage();
                });
        },
        init: function () {
            $("#code_search").on("click", function () {
                searchInput.validate();
            });
            $("#user_dni").on("keypress", function (e) {
                if (e.keyCode === 13) searchInput.validate();
            });
        }
    }

    var payment = {
        init: function () {
            $("#processpayment").click(function () {
                //$("#m_modal_6").modal("show");

                var termsAndConditionsChecked = $("#termsandconditions-policie").prop("checked");
                var cashRefundChecked = $("#cashrefund-policie").prop("checked");

                if (!termsAndConditionsChecked || !cashRefundChecked) {
                    swal("ADVERTENCIA", 'Para continuar debe aceptar los "Términos y Condiciones" y las "Políticas de Devolución".', "error");
                    return;
                }

                var paymentId = $("#processpayment").data("id");

                window.location.href = `/pago-de-inscripcion/${paymentId}/confirmacion-de-pago`;
            });
        }
    };

    return {
        init: function () {
            searchInput.init();
            payment.init();
        }
    }
}();

$(function () {
    InitApp.init();
})