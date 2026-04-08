var TutoringStudent = function () {

    var studentsDatatable = null;
    var messageForm = null;

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    var career = null;
    var term = null;

    today = mm + '/' + dd + '/' + yyyy;

    var options = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7 , 8]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV"
            },
            {
                extend: "excel",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7 ,8]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel",
                messageTop: function () {
                    return `Escuela: ${$("#careerHid").val()} Semestre: ${$("#select_term option:selected").text()}, Fecha: ${today}`;
                },
                
                
            }
        ],
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [[6, "asc"]],
        ajax: {
            url: "/tutor/tutorados/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;

                d.term = $("#select_term").val();
                d.search = $("#search").val().toUpperCase();
                term = $("#select_term").val();

                printPdf.careerStats.init(d.term);
            }
        },
        rowCallback: function (row, data, index) {
            if (data.disapproved) {
                //$(row).closest("tr").addClass("m-table__row--warning");
                $(row).closest("tr").css("background-color", "#ffb8226e");
            }
            if (data.risk) {
                //$(row).closest("tr").addClass("m-table__row--danger");
                $(row).closest("tr").css("background-color", "#f4516c9e");
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre completo", data: "name" },
            { title: "Documento", data: "document" },
            { title: "Usuario", data: "username" },
            { title: "Período de ingreso", data: "admissionTerm" },
            { title: "Escuela profesional", data: "career" },
            { title: "Ciclo", data: "academicYear" },
            { title: "Correo", data: "email" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                width: "250px",
                render: function (data, type, row) {
                    var url = `/tutor/tutorados/${row.studentId}/detalle?termId=${$("#select_term").val()}`.proto().parseURL();

                    var html = "";
                    html += `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail"><span><i class="la la-eye"></i><span>Ver Detalle</span></span></a> `;
                    html += `<button data-id="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-send"><span><i class="la la-paper-plane"></i><span>Enviar Mensaje</span></span></button> `;
                    return html;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            studentsDatatable.on("click", ".btn-send", function () {
                var id = $(this).data("id");
                $("#StudentId").val(id);
                $('#add_modal').on('shown.bs.modal', function () {
                    $('.note-toolbar-wrapper').removeAttr('style');
                    $('.note-toolbar').removeAttr('style');
                })
                $("#add_modal").modal("show");
            });
        }
    };

    var form = {
        send: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("#btnCreate").addLoader();
                $(formElement).find("input, textarea").prop("disabled", true);
                $.ajax({
                    url: $(formElement).attr("action"),
                    type: "POST",
                    data: data + "&TermId=" + $("#select_term").val()
                })
                    .always(function () {
                        $(formElement).find("#btnCreate").removeLoader();
                        $(formElement).find("input, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#add_modal").modal("hide");
                        
                    }).fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                cleanModal.init();
                messageForm.resetForm();
            }
        }
    }
    var summernote = {
        init: function (element, placeholder, max, callbackMax) {
            $(".summernote").summernote({
                lang: "es-ES",
                airMode: false,
                height: 300,
                toolbar: [
                  ['para', ['style']],
                  ['style', ['bold', 'italic', 'underline', 'clear']],
                  ['style', ['fontname']],
                  ['color', ['color']],
                  ['insert', ['link']],
                  ['fontsize', ['fontsize']],
                  ['action', ['undo', 'redo']],
                  ['para', ['ul', 'ol', 'paragraph']],
                  ['view', ['fullscreen', 'codeview', 'help']],
                ],
                //callbacks: {
                //    onKeydown: function (e) {
                //        var t = e.currentTarget.innerText;
                //        if (t.trim().length >= max) {
                //            //delete key
                //            if (e.keyCode != 8)
                //                e.preventDefault();
                //            // add other keys ...
                //        }
                //    },
                //    onKeyup: function (e) {
                //        var t = e.currentTarget.innerText;
                //        if (typeof callbackMax == 'function') {
                //            callbackMax(max - t.trim().length);
                //        }
                //    },
                //    onPaste: function (e) {
                //        var t = e.currentTarget.innerText;
                //        var bufferText = ((e.originalEvent || e).clipboardData || window.clipboardData).getData('Text');
                //        e.preventDefault();
                //        var all = t + bufferText;
                //        document.execCommand('insertText', false, all.trim().substring(0, 200));
                //        if (typeof callbackMax == 'function') {
                //            callbackMax(max - t.length);
                //        }
                //    }
                //}
                callbacks: {
                    onKeydown: function (e) {
                        var t = e.currentTarget.innerText;
                        if (t.trim().length >= max) {
                            //delete keys, arrow keys, copy, cut, select all
                            if (e.keyCode != 8 && !(e.keyCode >= 37 && e.keyCode <= 40) && e.keyCode != 46 && !(e.keyCode == 88 && e.ctrlKey) && !(e.keyCode == 67 && e.ctrlKey) && !(e.keyCode == 65 && e.ctrlKey))
                                e.preventDefault();
                        }
                    },
                    onKeyup: function (e) {
                        var t = e.currentTarget.innerText;
                        $('#maxContentPost').text(max - t.trim().length);
                    },
                    onPaste: function (e) {
                        var t = e.currentTarget.innerText;
                        var bufferText = ((e.originalEvent || e).clipboardData || window.clipboardData).getData('Text');
                        e.preventDefault();
                        var maxPaste = bufferText.length;
                        if (t.length + bufferText.length > max) {
                            maxPaste = max - t.length;
                        }
                        if (maxPaste > 0) {
                            document.execCommand('insertText', false, bufferText.substring(0, maxPaste));
                        }
                        $('#maxContentPost').text(max - t.length);
                    }
                }
            });

            jQuery.validator.setDefaults({
                // This will ignore all hidden elements alongside `contenteditable` elements
                // that have no `name` attribute
                ignore: ":hidden, [contenteditable='true']:not([name])"
            });

            //$('.summernote').on('summernote.keyup', function (e) {
            //    var text = $(this).next('.note-editor').find('.note-editable').text();
            //    var length = text.length;
            //    var num = 200 - length;

            //    if (length > 200) {
            //        $('#limite_normal').hide();
            //        $('#limite_vermelho').text(200 - length).show();
            //        //document.execCommand('insertText', false, all.trim().substring(0, 200));
            //        $(".summernote").summernote("code", text.substring(0, 200));
            //    }
            //    else {
            //        $('#limite_vermelho').hide();
            //        $('#limite_normal').text(200 - length).show();
            //    }

            //});
        }
    }

    var validate = {
        init: function () {
            messageForm = $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
                }
            });
        }
    }
    var cleanModal = {
        init: function () {
            $("#add_form_msg").hide();
            $("#Title").val("");
            $("#Body").val("");
            $("#maxContentPost").text("");
            $(".summernote").summernote("reset");
        }
    }
    var events = {
        init: function () {
            $("#add_modal").on("hidden.bs.modal", function () {
                form.send.reset();
            });
        }
    }
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var select2 = {
        init: function () {
            this.term.init();
            this.students.init();
        },
        term: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#select_term").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#select_term").val(result.selected).trigger("change.select2");
                    $("#select_term").on("change", function () {
                        datatable.init();
                        select2.careers.init();
                    }).trigger("change");
                });
            }
        },
        students: {
            init: function () {
                $(".select2-students").select2({
                    ajax: {
                        data: function (params) {
                            console.log(params);
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 500,
                        type: "GET",
                        url: "/api/alumnos/select2/get".proto().parseURL()
                    },
                    placeholder: "Alumno Regular",
                    dropdownParent: $(".select2-students").closest(".modal-body"),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                    $("#career-filter").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            }
        }
    }

    var printPdf = {
        careerStats: {
            init: function (termId) {
                $("#pdf-student").attr('href', `/tutor/tutorados/${termId}/pdf-student`);
            }
        }
    }

    return {
        init: function () {
            search.init();
            summernote.init('.summernote', '', 200, function (max) {
                $('#maxContentPost').text(max);
            });
            select2.init();
            events.init();
            //summernote.init();
            validate.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});