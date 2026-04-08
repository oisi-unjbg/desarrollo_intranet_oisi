var Topics = function () {
    var currentPage = 0;
    var numPerPage = 10;
    var table = $('#table-topics');

    var events = {
        init: function () {
            table.bind('repaginate', function () {
                table.find('tbody tr').hide().slice(currentPage * numPerPage, (currentPage + 1) * numPerPage).show();
            });

            $('#File').on('change', function () {
                let fileName = $(this).val();  
                $(this).next().next().html(fileName);
            });

            table.trigger('repaginate');
            var numRows = table.find('tbody tr').length;
            var numPages = Math.ceil(numRows / numPerPage);
            var pager = $('<div class="pager"></div>');
            for (var page = 0; page < numPages; page++) {
                $('<span class="page-number"></span>').text(page + 1).bind('click', {
                    newPage: page
                }, function (event) {
                    currentPage = event.data['newPage'];
                    table.trigger('repaginate');
                    $(this).addClass('active').siblings().removeClass('active');
                }).appendTo(pager).addClass('clickable');
            }
            pager.insertAfter(table).find('span.page-number:first').addClass('active');
        }
    }
    var validate = function () {
        $("#forums-modal-create-form").validate();

        $("#forums-modal-create").find("button[type=submit]").click(function () {
            mApp.block($("#forums-modal-create").find(".modal-content"));
        });
    }

    return {
        init: function () {
            validate();
            events.init();
        }
    }
    //var form = {
    //    tem: {
    //        submit: function (formElement) {
    //            var data = $(formElement).serialize();
    //            $(formElement).find(".btn-submit").addLoader();
    //            $(formElement).find("input, select, textarea").prop("disabled", true);
    //            $.ajax({
    //                data: data,
    //                type: "POST",
    //                url: $(formElement).attr("action")
    //            })
    //                .always(function () {
    //                    $(formElement).find(".btn-submit").removeLoader();
    //                    $(formElement).find("input, select, textarea").prop("disabled", false);
    //                })
    //                .done(function () {
    //                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    //                    window.location.href = '';
    //                    $("#forums-modal-create").modal("hide");
    //                })
    //                .fail(function (e) {
    //                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
    //                    if (e.responseText != null) $("#createAlertText").html(e.responseText);
    //                    else $("#createAlertText").html(_app.constants.ajax.message.error);
    //                    $("#createAlert").removeClass("m--hide").show();
    //                });
    //        },
    //        reset: function () {
    //            createForm.resetForm();
    //            $("#createAlert").addClass("m--hide").hide();
    //        }
    //    }
        
    //};

    //var events2 = {
    //    init: function () {
    //        $("#forums-modal-create").on("hidden.bs.modal", function () {
    //            form.tem.reset();
    //        });
    //    }
    //}

    //var validate = {
    //    init: function () {
    //        createForm = $("#forums-modal-create-form").validate({
    //            submitHandler: function (formElement, e) {
    //                e.preventDefault();
    //                form.tem.submit(formElement);
    //            }
    //        });
    //    }
    //}

    //return {
    //    init: function () {
    //        validate.init();
    //        events2.init();
    //        events.init();
    //    }
    //}
}(); 

$(function () {
    Topics.init();
});

 