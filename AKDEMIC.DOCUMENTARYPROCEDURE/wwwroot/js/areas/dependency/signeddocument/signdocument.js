var InitApp = function () {
    //var downloadCheck = 0;
    var attempt = 1;
    var counter = 3;
    var checkTime = 4000;

    var digitalSignature = {
        events: function () {

            $(".bit4id-sign").on("click", ".bit4-link", function (event) {
                event.stopPropagation();
                event.preventDefault();

                if ($.trim($('#document-name').val()) == '') {
                    alert('Debe ingresar un nombre del documento');
                    return;
                }

                mApp.block("#sign_portlet", { message: `Conectando con el cliente...` });

                $.ajax({
                    url: "/dependencia/documentos-digitales/guardar".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: $("#document-id").val(),
                        fileName: $("#document-name").val()
                    }
                })
                    .done(function (data) {
                        window.location.href = $(".bit4-link").attr("href");
                        setTimeout(status.check, checkTime);
                    })
                    .fail(function (error) {
                        toastr.error("Ocurrió un problema en el serviddor", "Error");
                        mApp.unblock(".m-portlet__body");
                    })
                    .always(function () {
                    });
            });


            $("#bit4id-status").on("DOMSubtreeModified", function () {
                var channelstatus = this.innerHTML;

                console.log(channelstatus);

                if (channelstatus == "Disconnected:cancelled") {
                    console.log("refresh");
                    window.location.href = window.location.href;
                }

                if (channelstatus != "connected") {
                    //window.location.replace("/dependencia/documentos-digitales/resultado");
                    window.location.href = window.location.href;
                }
                else {
                    //other errors

                }
            });
        }
    }

    var pdfViewer = {
        init: function () {
            //PDFObject.embed(`/pdf/${$("#document-path").val()}`.proto().parseURL(), "#pdf-viewer");
            PDFObject.embed($("#document-url").val(), "#pdf-viewer");
        }
    };

    var status = {
        check: function () {
            if ($("#bit4id-status").html() != "connected") {
                attempt++;

                if (attempt > counter) {
                    //downloadCheck = 1;
                    attempt = 1;

                    //downloadCheck = 0;
                    if (navigator.appVersion.indexOf("Mac") != -1) {
                        //window.location.href = "files/4identity.pkg";
                        alert("Debe instalar el cliente correspondiente a su sistema operativo");
                    }
                    else if (navigator.appVersion.indexOf("Win") != -1) {
                        alert("Debe instalar el cliente para hacer uso de la firma digital");
                        window.location.href = "/files/4identity-csp.exe".proto().parseURL();
                    }
                    else {
                        alert("No hay cliente compatible con su sistema operativo");
                    }

                    mApp.unblock("#sign_portlet");
                }
                else {
                    mApp.block("#sign_portlet", { message: `Conectando con el cliente... Intento ${attempt}/${counter}` });
                    setTimeout(status.check, checkTime);
                }
            }
            else {
                //mApp.unblock("#sign_portlet");
                mApp.block("#sign_portlet", { message: `Firmando el documento...` });
            }
        }
    };

    return {
        init: function () {
            pdfViewer.init();
            digitalSignature.events();
        }
    }
}();

$(function () {
    InitApp.init();
});