var InitApp = function () {
    var form = {
        init: function () {
            $("#add-vacants-modal-form").validate({
                submitHandler: function (e) {

                    var dataSend = new Array();

                    var careerTermId = $("#careerTermId").val();
                    var academicProgramId = $("#academicprogram-select").val();
                    var elements = document.getElementById("add-vacants-modal-form").elements;

                    for (var i = 0; i < elements.length; i++) {
                        if ($(elements[i]).attr('type') === "number") {
                            var vacant = {
                                Number: $(elements[i]).val(),
                                AdmissionTypeId: $(elements[i]).data('admisiontypeid'),
                                Id: $(elements[i]).data('id')
                            };
                            dataSend.push(vacant);
                        }
                    }

                    mApp.block("#add-vacants-modal-form");

                    $.ajax({
                        url: "/admin/vacantes/registrar-vacantes".proto().parseURL(),
                        type: "POST",
                        data: {
                            model: dataSend,
                            careerTermId: careerTermId,
                            academicProgramId: academicProgramId
                        }
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (errorMessage) {
                            toastr.error(_app.constants.toastr.message.error.create, errorMessage.responseText);
                        })
                        .always(function () {
                            mApp.unblock("#add-vacants-modal-form");
                        });
                }
            });
        }
    };

    var select = {
        academicProgram: {
            init: function () {
                var careerId = $("#careerId").val();
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#academicprogram-select").select2({
                        data: data.items
                    });

                    $("#academicprogram-select").on("change", function () {
                        methods.loadVacant();
                    });

                    $("#academicprogram-select").trigger("change");
                });
            }
        },
    };

    var methods = {
        loadVacant: function () {
            var id = $("#careerTermId").val();
            var programId = $("#academicprogram-select").val();
            mApp.block("#admissiontype-container");

            $.ajax({
                url: `/admin/vacantes/agregar-vacantes/${id}/get`.proto().parseURL(),
                type: 'GET',
                data: {
                    academicProgramId: programId
                }
            })
                .done(function (result) {
                    var div = "";
                    if (result.length > 0) {
                        div += '<div class="row">';

                        for (var i = 0; i < result.length; i++) {
                            div += '<div class="col-md-4">';
                            div += '<div class="form-group m-form__group row">';
                            div += `<label for="example-text-input" class="col-8 col-form-label">${result[i].name}</label>`;
                            div += '<div class="col-4">';
                            div += `<input name="${result[i].name}" class="form-control m-input" type="number" value="${result[i].number}" data-admisionTypeId="${result[i].admissionTypeId}" data-id="${result[i].id}" required>`;
                            div += '</div>';
                            div += '</div>';
                            div += '</div>';
                        }

                        div += '</div>';
                    }
                    else {
                        div += '<h5 class="text-center">No presenta modalidades asignadas a este proceso</h5>';
                    }

                    $("#admissiontype-container").html(div);
                })
                .fail(function () {
                    toastr.error("Error al cargar las carreras", _app.constants.toastr.title.error);
                })
                .always(function () {
                    mApp.unblock("#admissiontype-container");
                });
        }
    };

    return {
        init: function () {
            form.init();
            select.academicProgram.init();
        }
    };
}();

$(function () {
    InitApp.init();
});