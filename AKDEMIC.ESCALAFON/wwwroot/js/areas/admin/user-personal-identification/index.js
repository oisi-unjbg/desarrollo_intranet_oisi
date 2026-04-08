
var userDocuments = function () {
    var modal = {
        pdfViewer: {
            show: function (url, name) {
                var template = `<object width="100%" height="500" hspace="0" vspace="0" src="/documentos/${url}">
                                     <embed width="100%" height="500" hspace="0" vspace="0" src="/documentos/${url}">
                                </object>`;

                $("#file-container").html(template);   
                $("#modal-text-title").text(name);

                $("#pdfViewerModal").modal("toggle");
            },
            events: function () {

            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.pdfViewer.init();
        }
    };
    
    var form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));

            $("#personal-documents-form input").attr("disabled", true);
            $(".btn-save").attr("disabled", true);
            showPageLoaderForSaving();

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
            .always(function () {
            })
            .done(function (result) {
                location.reload();
            })
            .fail(function (e) {
                $("#personal-documents-form input").attr("disabled", false);
                $(".btn-save").attr("disabled", false);
                hidePageLoader();
                showToastrFail(e.responseText);
            });
        }
    };

    var events = {
        init: function () {
            $(".btn-save").on("click",function () {
                $("#personal-documents-form").submit();
            });

            $(".btn-viewDocument").on("click", function () {
                var url = $(this).data("url");
                var name = $(this).data("name");
                modal.pdfViewer.show(url, name);
            });
        }
    }

    var validate = {
        init: function () {
            $("#personal-documents-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function() {
            validate.init();
            events.init();
        }
    };

}();

$(function () {
    userDocuments.init();
});
