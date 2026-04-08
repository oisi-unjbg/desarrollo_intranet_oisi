var Companies = function () {

    var report = {
        init: function () {
            this.pdf.init();
            this.excel.init();
        },
        pdf: {
            init: function () {
                $("#btnPdf").on("click", function () {
                    report.pdf.download();
                });
            },
            download: function () {
                $("#btnPdf").addLoader();
                $.fileDownload(`/directorio-de-empresas/reporte-pdf`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                .done(function () {
                    $("#btnPdf").removeLoader();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (error) {
                    $("#btnPdf").removeLoader();
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                
                });
            }
        },
        excel: {
            init: function () {
                $("#btnExcel").on("click", function () {
                    report.excel.download();
                });
            },
            download: function () {
                $("#btnExcel").addLoader();
                $.fileDownload(`/directorio-de-empresas/reporte-excel`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                    .done(function () {
                        $("#btnExcel").removeLoader();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function (error) {
                        $("#btnExcel").removeLoader();
                        toastr.error(error.responseText, _app.constants.toastr.title.error);

                    });
            }
        }
    };
    var search = "";
    var start = 0;
    var modal = function () {
        $("#invite-enterprise").on('click', function (e) {
            e.preventDefault();
            $("#ModalInviteEnterprise").modal('show');
        });
    };

    var validate = function () {
        $("#form-invite-enterprise").validate({
            rules: {
                Email: {
                    email:true
                }
            },
            submitHandler: function (form) {
                $("#sendInvite").addLoader();
                $.ajax({
                    type: 'POST',
                    url: `/directorio-de-empresas/invitar-empresa`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#ModalInviteEnterprise").modal('hide');
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#form-invite-enterprise").validate().resetForm();
                        $("#sendInvite").removeLoader();
                    }
                });

            }

        });
    };

    var page = {
        init: function () {
            this.load();
        },
        load: function () {
            search = $("input.form-control").val();
            $("#company-data").html("");
            $("#pagination .pagination").html("");
            $("#btnSearchCompanies").addLoader();
            $.ajax({
                url: (`/directorio-de-empresas/list/${start}/${search}`).proto().parseURL(),
                type: "GET",
                success: function (result) {
                    var html = "";
                    for (var i = 0; i < result.list.length; i++) {
                        html += '<div class="col-xl-4 col-lg-6 col-md-12 col-sm-12 box-tamano">';
                        html += '    <div class="box-reporte">';
                        if (result.list[i].isUserFavorite) {
                            html += `        <button style="float: right;margin: 10px 10px 0px 0px;" type="button" data-favorite="1" data-id="${result.list[i].id}" class="btn btn-success btn-sm btn-favorite"><i class="fa fa-star"></i></button>`;
                        } else {
                            html += `        <button style="float: right;margin: 10px 10px 0px 0px;" type="button" data-favorite="0" data-id="${result.list[i].id}" class="btn btn-danger btn-sm btn-favorite"><i class="fa fa-star"></i></button>`;
                        }

                        html += '        <img src="../images/demo/company.jpg" style="height: 120px;">';
                        html += '        <div class="box-oferta-datos">';
                        html += '            <div style="text-align:center;">' + result.list[i].name + '</div>';
                        html += '            <div class="description" style="text-align:center;">' + result.list[i].type + '</div>';
                        html += '            <hr class="hr-box-reporte">';
                        html += '            <div class=""><i class="flaticon-users"></i>&emsp;' + result.list[i].size + '</div>';
                        html += '            <div class="description"><i class="la la-toggle-right"></i>&emsp;' + result.list[i].description + '</div>';
                        html += '        </div>';
                        html += '        <a href="/directorio-de-empresas/detalle/' + result.list[i].id + '" class="btn btn-default" style="width: 100%;"><i class="icmn-eye padding-right-10"></i>VER MÁS &gt;&gt;</a>';
                        html += '    </div>';
                        html += '</div>';
                    }
                    $("#company-data").html(html);
                    var pagination = "";
                    for (var i = 0; i < Math.ceil(result.count / 6); i++) {
                        if (i == start)
                            pagination += `<li class="btn-primary"><a>${i + 1}</a></li>`;
                        else
                            pagination += `<li class="btn-secondary"><a>${i + 1}</a></li>`;
                    }
                    $("#pagination .pagination").html(pagination);

                    $("ul.pagination li:nth-child(n).btn-secondary").click(function () {
                        start = parseInt(this.textContent) - 1;
                        $("#btnSearchCompanies").click();
                    });

                    $(".btn-favorite").on('click', function () {
                        var btn = $(this);
                        page.favoriteCompany.change(btn);
                    });

                    $("#btnSearchCompanies").removeLoader();
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $("#btnSearchCompanies").removeLoader();
                }
            });
        },
        favoriteCompany: {
            changeButtonColor: function (btn, isFavorite) {
                if (isFavorite) {
                    btn.data("favorite", 1);
                    btn.removeClass("btn-danger").addClass("btn-success");
                } else {
                    btn.data("favorite", 0);
                    btn.removeClass("btn-success").addClass("btn-danger");
                }
            },
            change: function (btn) {
                btn.addLoader();
                var companyId = btn.data("id");
                var isFavoriteBtn = btn.data("favorite");
                let isFavorite = false;

                if (isFavoriteBtn == "1") {
                    isFavorite = false;
                } else if (isFavoriteBtn == "0") {
                    isFavorite = true;
                } else {
                    return false;
                }

                $.ajax({
                    url: (`/directorio-de-empresas/cambiar-favoritos`).proto().parseURL(),
                    type: "POST",
                    data: {
                        companyId: companyId,
                        isFavorite: isFavorite
                    }
                }).done(function () {
                    btn.removeLoader();
                    page.favoriteCompany.changeButtonColor(btn, isFavorite);
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    btn.removeLoader();
                }).always(function () {
                    btn.removeLoader();
                });
            }
        }
    };

    var events = function () {
        $("#btnSearchCompanies").click(function () {
            page.load();
        });
    };

    return {
        init: function () {
            report.init();
            events();
            modal();
            validate();
            page.init();
        }
    };
}();

$(function () {
    Companies.init();
});