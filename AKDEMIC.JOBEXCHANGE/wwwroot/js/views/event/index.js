var Events = function () {

    var CurrentEventId = null;
    var table = $('#table-events');

    var divInitRow = '<tr class=""><td><div class="row row-event">';
    var divCloseRow = '</tr></td></div>';

    var modal = {
        init: function () {
            this.eventInscription.init();
        },
        eventInscription: {
            object: $("#inscription-form").validate({
                submitHandler: function (form, e) {
                    $("#btnInscription").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $("#inscription_modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#btnInscription").removeLoader();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                        $("#btnInscription").removeLoader();
                    }).always(function () {
                        $("#btnInscription").removeLoader();
                    });
                }
            }),
            show: function () {
                this.clear();
                $("#btnInscription").removeLoader();
                $("#inscription_modal").modal("toggle");
            },
            clear: function () {
                $("#add_form_msg").removeClass("m--hide").hide();
                modal.eventInscription.object.resetForm();
            },
            events: function () {
                $('#inscription_modal').on('hidden.bs.modal', function () {
                    modal.eventInscription.clear();
                });
            },
            init: function () {
                modal.eventInscription.events();
            }
        }
    };

    var select2 = {
        init: function () {
            this.eventTypes.init();
            this.documentTypes.init();
        },
        documentTypes: {
            init: function () {
                $("#select_documentTypes").select2();
            }
        },
        eventTypes: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/tipos-de-eventos").proto().parseURL()
                }).done(function (result) {
                    $("#select_eventtype").select2({
                        data: result
                    })
                });
            },
            events: function () {
                $("#select_eventtype").on("change", function () {
                    $(".pager").remove();
                    $("#table-events tbody").empty();
                    tablejs.init();
                });
            }
        }
    };



    var tablejs = {
        paginate: function () {
            var currentPage = 0;
            var numPerPage = 3;
            table.bind('repaginate', function () {
                table.find('tbody tr').hide().slice(currentPage * numPerPage, (currentPage + 1) * numPerPage).show();
            });

            table.trigger('repaginate');
            var numRows = table.find('tbody tr').length;
            console.log(numRows);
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

            $(".btn-inscription").on('click', function () {
                var id = $(this).data('id');
                $('#inscription-form [name="EventId"').val(id);
                modal.eventInscription.show();
            });

            $(".btn-read-more").on('click', function () {
                var id = $(this).data('id');
                CurrentEventId = id;
                $.ajax({
                    url: `/inscripcion_eventos/obtener-evento/${id}`,
                    type: "GET",
                    success: function (result) {
                        datatable.files.reload();
                        var modal = $("#detail_modal");
                        modal.find(".event-name").text(result.eventName);
                        modal.find(".event-date").text(result.eventDate);
                        modal.find(".event-image").attr("src", `/imagenes/${result.pathPicture}`);
                        modal.find(".event-range").text(`Desde : ${result.registrationStartDate} Hasta : ${result.registrationEndDate}`);
                        modal.find(".event-type").text(result.eventTypeName);
                        modal.find(".event-creator").text(result.creator);
                        modal.find(".event-description").text(result.description);

                        if (result.urlVideo != null && result.urlVideo != "") {
                            $(".url_container").removeClass("d-none");
                            modal.find(".event-urlvideo").attr("href", urlVideo);

                        } else {
                            $(".url_container").addClass("d-none");
                        }
                    },
                    error: function (errormessage) {
                    }
                });
            });
        },
        init: function () {
            $.ajax({
                url: ('/inscripcion_eventos/obtener-eventos-publicos').proto().parseURL(),
                type: 'GET',
                success: function (events) {
                    $("#table-events tbody").append(events);
                    tablejs.paginate();
                }
            });
        }
    }

    var datatable = {
        files: {
            object: null,
            options: {
                ajax: {
                    url: `/inscripcion_eventos/get-archivos`,
                    type: "GET",
                    data: function (data) {
                        data.eventId = CurrentEventId;
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Archivo",
                        render: function (row) {
                            var tpm = `<a href="/documentos/${row.urlFile}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Descargar"><span><i class="la la-download"></i><span>Descargar</span></span></a> `;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.files.object == null) {
                    datatable.files.object = $("#table_files").DataTable(datatable.files.options);
                } else {
                    datatable.files.reload();
                }
            }
        }
    }

    return {
        init: function () {
            tablejs.init();
            select2.init();
        }
    }
}();


$(function () {
    Events.init();
});

