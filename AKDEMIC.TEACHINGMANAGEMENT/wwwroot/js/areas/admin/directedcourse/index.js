var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/cursos-dirigidos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "courseCode",
                        title: "Cod"
                    },
                    {
                        data: "courseName",
                        title: "Curso",
                    },
                    {
                        data: "teacher",
                        title: "Docente",
                        render: function (row) {
                            if (row === "" || row === null) {
                                return "Sin asignar";
                            } else {
                                return row;
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-grade"><span><i class="la la-edit"></i><span> Asignar docente</span></span></a>`;
                        }
                    }
                ],
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on("click", ".btn-grade", function () {
                        var object = $(this).data("object");

                        object = object.proto().decode();

                        modal.load(object);
                    });
            },
            reload: function () {
                datatable.requests.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.requests.reload();
            });

            $("#add-user-select2").select2({
                placeholder: "Buscar...",
                dropdownParent: $("#request-directedcourse-modal"),
                ajax: {
                    url: "/profesores/get/v2",
                    delay: 250,
                    type: 'GET',
                },
                allowClear: true,
                minimumInputLength: 3
            });
        }
    };

    var modal = {
        load: function (data) {
            $("#Id").val(data.id);
            $("#request-directedcourse-modal").modal("toggle");
            $("#request-directedcourse-modal").find(":input").attr("disabled", true);
            $.ajax({
                url: `/admin/cursos-dirigidos/get-docente-asignado?id=` + data.id,
                type : "GET"
            })
                .done(function (data) {

                    if (data.teacherSection === null || data.teacherSection === undefined) {
                        $('#add-user-select2').val(null).trigger("change");
                    } else {
                        if ($('#add-user-select2').find("option[value='" + data.teacherSection.id + "']").length) {
                            $('#add-user-select2').val(data.teacherSection.id).trigger('change');
                        } else {
                            var newOption = new Option(data.teacherSection.text, data.teacherSection.id, true, true);
                            $('#add-user-select2').append(newOption).trigger('change');
                        } 
                    }

                    $("#directedcourse-form").find("[name='ResolutionFile']").val(null);
                    $("#directedcourse-form").find(".custom-file-label").text("Seleccionar archivo...");

                    if (data.resolution === null || data.resolution === undefined) {
                        $("#directedcourse-form").find("[name='ResolutionNumber']").val(null);
                        $("#directedcourse-form").find(".resolution_file_div").addClass("d-none");
                        $("#directedcourse-form").find(".download_resolution").attr("href", "#");

                    } else {
                        $("#directedcourse-form").find("[name='ResolutionNumber']").val(data.resolution.number);
                        $("#directedcourse-form").find(".resolution_file_div").removeClass("d-none");
                        $("#directedcourse-form").find(".download_resolution").attr("href", `/documentos/${data.resolution.filePath}`);
                    }

                    $("#request-directedcourse-modal").find(":input").attr("disabled", false);
                })
        }
    };

    var form = {
        directedcourse: {
            object: null,
            clear: function () {
                this.object.resetForm();
            },
            init: function () {
                this.object = $("#directedcourse-form").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        var formData = new FormData($("#directedcourse-form")[0]);
                        mApp.block("#directedcourse-form");

                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            processData: false,
                            contentType: false,
                        })
                            .done(function () {
                                $(".modal").modal("hide");
                                $(".m-alert").addClass("m--hide");
                                $("#directedcourse-form").trigger("reset");
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.requests.reload();
                            })
                            .fail(function (error) {
                                if (error.responseText !== null && error.responseText !== "") $("#directedcourse_msg_txt").html(error.responseText);
                                else $("#directedcourse_msg_txt").html(_app.constants.ajax.message.error);

                                $("#directedcourse-modal-form-alert").removeClass("m--hide").show();
                            })
                            .always(function () {
                                mApp.unblock("#directedcourse-form");

                            });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            datatable.requests.init();
            search.init();
            form.directedcourse.init();
        }
    };
}();

$(function () {
    InitApp.init();
});