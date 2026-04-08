var gallery = function () {
    var table = {
        events: {
            loadData: function (page) {
                $("#ajax_data").html('');

                url = `/admin/galeria/get/${$("#PublicationId").val()}?search=${$("#search").val()}&page=${page}`.proto().parseURL();

                mApp.block("#ajax_data", {
                    message: "Cargando Imagenes/Videos..."
                });

                $.ajax({
                    url: url
                }).done(function (result) {
                    $("#ajax_data").html(result);
                    table.events.init();
                    mApp.unblock("#ajax_data");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            onSearch: function () {
                $("#search").doneTyping(function () {
                    table.events.loadData(0);
                });
            },
            onNextPage: function () {
                $(".page").on("click", function () {
                    var page = $(this).data("page");
                    table.events.loadData(page);
                });
            },
            onDownload: function () {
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
            },
            onLoadImages: function () {
                $(".image-net").on("error", function () {
                    $(this).attr("src", "../../../images/video-placeholder.jpg");
                });
            },
            onDelete: function () {
                $('.btn-delete-image').on("click", function () {
                    var id = $(this).data("id");
                    mApp.blockPage();
                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: `/admin/galeria/eliminar/${id}`,
                                    type: "post"
                                }).done(function () {
                                    table.events.loadData(0);
                                    swal({
                                        type: "success",
                                        title: "Hecho!",
                                        confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: "El registro fue eliminado satisfactoriamente."
                                    });
                                }).fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                });
                            });
                        }
                    });
                    mApp.unblockPage();
                });
            },
            init: function () {
                this.onNextPage();
                this.onDownload();
                this.onDelete();
                this.onSearch();
                this.onLoadImages();
            }
        },
        init: function () {
            table.events.loadData(0);
        }
    };

    return {
        init: function () {
            table.init();
        }
    };

}();



$(function () {
    gallery.init();
});