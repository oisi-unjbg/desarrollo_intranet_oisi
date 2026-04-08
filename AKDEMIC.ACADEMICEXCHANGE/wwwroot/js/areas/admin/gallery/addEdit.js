var InitApp = function () {
    var SelectAcademicAgreement = {
        Init: function () {

        },
    };
    var IFormFile = {
        Init: function () {
            $('#File').bind('change', function () {
                if (this.files[0].size >= (1024 * 1024 * 50)) {
                    this.files[0] = null;
                    $('.document-file-label').text("Seleccione un archivo");
                    $(this).val('');
                    toastr.error("Tamaño máximo de archivo 100 Mb", _app.constants.toastr.title.error);
                }
                var input = this;
                if (input.files && input.files[0]) {
                    var reader = new FileReader();

                    reader.onload = function (e) {
                        $('#imagePreview').attr('src', e.target.result);
                    }

                    reader.readAsDataURL(input.files[0]);
                }
            });
        }
    }

    return {
        init: function () {
            SelectAcademicAgreement.Init();
            //SelectFaculty.Init();
            //SelectStatus.Init();

            IFormFile.Init();
            $(".btn-form-save").on('click', function () {
                var form = $("#galleryForm");
                if (form.valid()) {
                    $(this).addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    form.submit();
                }
            });
            $('.btn-download-image').on("click", function () {
                var url = $(this).data("url");
                window.open(url, '_blank');
            });
        }
    }
}();


$(function () {
    InitApp.init();
});