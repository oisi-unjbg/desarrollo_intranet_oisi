var portalindex = function () {
    var pageActive = 0;
    var recordsPerPage = 16;
    var isLoading = false;
    var currentType = null;
    var items = {
        object: $("#container_items"),
        events: {
            load: function () {
                isLoading = true;
                mApp.block(".container_items", {
                    message: "Cargando items..."
                });

                var data = {
                    currentNumber: pageActive,
                    recordsPerPage: recordsPerPage,
                    filterType: currentType,
                    searchValue: $("#m_quicksearch_input").val()
                };

                $.ajax({
                    url: "/directorio/get-people-in-charge",
                    type: "POST",
                    data: data
                })
                    .done(function (e) {
                        if (e.data.length <= 0) {
                            $("#alert_none").removeClass("d-none");
                        } else {
                            $("#alert_none").addClass("d-none");
                        }

                        var html = "";
                        $.each(e.data, function (i, v) {
                            var photo = v.photo === null ? "../../images/demo/user.png" : `/imagenes/${v.photo}`;

                            html += `<div class="col-xl-3 col-md-4 col-sm-6">
                                    <div class="m-portlet m-portlet--bordered-semi m-portlet--full-height  m-portlet--rounded-force portlet_item">
                                        <div class="m-portlet__body">
                                            <div class="d-flex justify-content-center">
                                                <div class="item_image_container">
                                                    <img src="${photo}" />
                                                </div>
                                            </div>

                                            <div class="item_details row">
                                                <span class="item_title col-12">${v.name}</span>
                                                ${v.dependency === null ? `` : `<span class="item_dependency col-12">${v.dependency}</span>`}
                                                <span class="item_charge col-12">${v.charge}</span>
                                                <a href="javascript:;" class="item_email col-12">${v.email}</a>
                                                <span class="items_general_details col-12">Telf. ${v.phoneNumber}</span>
                                                ${v.annex === null ? `` : `<span class="items_general_details col-12">Anexo. ${v.annex}</span>`}
                                            </div>
                                        </div>
                                    </div>
                                </div>`;
                        });
                        $(".container_items").html(html);
                        items.events.loadPagination(e.recordsFiltered);
                        isLoading = false;
                    })
                    .fail(function (e) {
                        toastr.error("Ocurrio un error en el servidor al procesar los datos.","Error!");
                    })
                    .always(function () {
                        mApp.unblock(".container_items");
                    });
            },
            onChangePage: function () {
                $(".container_pagination").on("click", ".page-action", function () {
                    var page = $(this).data("page");
                    pageActive = parseInt(page)-1;
                    items.events.load();
                });
            },
            loadPagination: function (recordsFiltered) {
                //if (recordsFiltered === 0) return;
                var totalPages = 1;
                if (recordsFiltered > recordsPerPage) {
                    var count = recordsFiltered / recordsPerPage;
                    if (count > parseInt(count)) count = parseInt(count)+1;
                    totalPages = count;
                }
                var divPagination = $(".container_pagination");
                var html = "";
                html += `<nav><ul class="pagination justify-content-end">`;

                for (var i = 0; i < totalPages; i++) {
                    if (totalPages > 10) {
                        if (i === 0 || i === totalPages - 1 || i === pageActive || i === pageActive + 1 || i === pageActive - 1) {

                            if ((i === totalPages - 1 && pageActive !== totalPages - 2 && pageActive !== totalPages - 1 && pageActive !== totalPages - 2 && pageActive !== totalPages - 3) ||
                                (i === pageActive - 1 && pageActive !== 1 && pageActive !== 2)) {
                                html += `<li class="page-item"><a class="page-link" href="javascript:;">...</a></li>`;
                            }
                            html += `<li class="page-item ${(i === pageActive) ? 'active' : ''}"><a data-page=${i + 1} class="page-link page-action" href="javascript:;">${i + 1}</a></li>`;
                        }

                    } else {
                        html += `<li class="page-item ${(i === pageActive) ? 'active' : ''}"><a data-page=${i + 1} class="page-link page-action" href="javascript:;">${i + 1}</a></li>`;
                    }
                }

                html += "</ul></nav>";
                divPagination.html(html);
            },
            init: function () {
                this.onChangePage();
                this.load();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var events = {
        onChangeFilter: function () {
            $("#submenu_directory_items").on("click", ".filter_type_option", function () {
                if (!isLoading) {
                    pageActive = 0;
                    currentType = $(this).data("type");
                    $("#m_quicksearch_input").val("");
                    items.events.load();
                    $("#submenu_directory_items").find(".filter_type_option").removeClass("item_active");
                    $(this).addClass("item_active");
                }
            });
        },
        onSearch: function () {
            $("#m_quicksearch_input").doneTyping(function () {
                pageActive = 0;
                items.events.load();
            });
        },
        onClear: function () {
            $("#m_quicksearch_close").on("click", function () {
                $("#m_quicksearch_input").val("");
                items.events.load();
            });
        },
        init: function () {
            this.onChangeFilter();
            this.onSearch();
            this.onClear();
        }
    };

    return {
        init: function () {
            items.init();
            events.init();
        }
    };
}();

$(function () {
    portalindex.init();
})