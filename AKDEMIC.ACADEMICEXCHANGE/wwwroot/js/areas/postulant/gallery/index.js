var InitApp = function () {
    var GalleryTable = {
        loadTable: function (page) {
            $("#ajax_data").html('');
            url = `/postulante/galeria/get/${$("#AcademicAgreementId").val()}?search=${$("#search").val()}&page=${page}`.proto().parseURL();
            mApp.blockPage();
            $.ajax({
                url: url
            }).done(function (result) {
                $("#ajax_data").html(result);
                GalleryTable.events.init();
                mApp.unblockPage();
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            });
        },
        events: {
            init: function () {
                $(".page").on("click", function () {
                    GalleryTable.loadTable($(this).data("page"));
                });
                $('.btn-download-image').on("click", function () {
                    var id = $(this).data("id");
                    var mainurl = $(this).data("url");
                    if (mainurl.toLowerCase().indexOf("http") >= 0) {
                        window.open(mainurl, "_blank");
                        return;
                    }
                    var url = `/descargar/becas/galeria/${id}`;
                    window.open(url,"_blank");

                    /*var $button = $(this);
                    $button.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.fileDownload(url, {
                        successCallback: function () {
                            toastr.success("El archivo ha sido descargado.", "Hecho");
                            $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        },
                        failCallback: function () {
                            toastr.error("Error al descargar el archivo..", "Error");
                            $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        }
                    });*/
                });
                $("img").on("error", function () {
                    $(this).attr("src", "../../../images/video-placeholder.jpg");
                });
           }
        },

        init: function () {
            this.loadTable(0);
            this.events.init();
            $("#search").doneTyping(function () {
                this.loadTable(0);
            });
        }
    };
    return {
        init: function () {
            GalleryTable.init();
        }
    }
}();


$(function () {
    InitApp.init();
});