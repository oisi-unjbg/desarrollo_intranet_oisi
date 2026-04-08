var jqFirmaPeru = jQuery.noConflict(true);

function signatureInit() {
    swal({
        title: 'Proceso iniciado',
        html: 'Cargando aplicación de firma digital...',
        type: "info",
        onOpen: () => {
            swal.showLoading();
        }
    });
}

function signatureOk() {
    swal({
        type: "success",
        title: "Documento firmado",
        text: "Finalizó la firma del documento con éxito",
        confirmButtonText: "Excelente",
        allowOutsideClick: false
    })
        .then(() => {
            window.location.href = '/profesor/actas';
        })
}

function signatureCancel() {
    swal({
        type: "error",
        title: "Proceso cancelado",
        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
        confirmButtonText: "Entendido",
        text: "Se ha cancelado la firma del documento"
    });
}

function sendParam() {
    var params = {
        "param_url": $("#ParamUrl").val(),
        "param_token": $("#Id").val(),
        "document_extension": "pdf"
    };

    let objJsonStr = JSON.stringify(params);
    let objJsonB64 = btoa(objJsonStr);

    var port = '48596';

    startSignature(port, objJsonB64);
}

var index = function () {

    var events = {
        initPdf: function(){
            var options = {
                height: "1000px",
                pdfOpenParams: { view: 'FitV' }
            };

            PDFObject.embed($("#FullFilePath").val(), "#evaluation-report-pdf-viewer", options);
        },
        init: function () {
            this.initPdf();
        }
    }


    return {
        init: function () {
            events.init();
        }
    }
}();

$(function () {
    index.init();
});