app.controller('ReadingController', function (readParameters, $scope, $http) {

    $scope.ReadingId = readParameters.get("r");

    $http.get("/web/reading/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listReading = result.data;
    }).catch(function (result) {
    });
})

app.controller('AddEditReadingController', function (readParameters, $scope, $http) {

    $scope.ReadingId = readParameters.get("r");
    $scope.fileVal = '';

    $http.get("/web/unit/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listContents = result.data;
    }).catch(function (result) {
        $scope.listContents = [];
    });

    $http.get("/web/reading/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listReading = result.data;
    }).catch(function (result) {
        $scope.listReading = [];
    });

    $http.get("/web/reading/detail", {
        params: { "r": $scope.ReadingId }
    }).then(function (result) {
        $scope.reading = result.data;
    }).catch(function (result) {
    });

    $("#imgInp").on("change", function (e) {
        if (e.target.files.length == 0) {
            $scope.fileVal == '';
            $("#blah").text('');
        }
        else {
            $scope.fileVal = e.target.files[0];
            $("#blah").text(e.target.files[0].name);
        }
        setInterval(function () { $scope.$apply(); }, 1);
    });
    $scope.clearFile = function () {
        $scope.fileVal = '';
        setInterval(function () { $scope.$apply(); }, 1);
        $("#blah").text('');
        $("#imgInp").val(null);
    };

    var resetConfirmation = function (message) {
        var elem = $('#SubmittingButtonCustom');
        elem.addClass('btn-def').removeClass('lr-button-submitting');
        elem.attr('disabled', false);
        elem.html('Guardar');
        swal({
            title: "!Error!",
            text: message,
            type: "error",
            showCancelButton: false,
            confirmButtonColor: "#EF5350",
            confirmButtonText: "Aceptar",
            closeOnConfirm: false
        });
    };
    $scope.submit = function () {
        if (!$("[name='Title']").val() || !$("[name='Description']").val()) {
            resetConfirmation("Complete los campos requeridos");
            return false;
        }
        else if ((document.getElementById("imgInp").files[0] == undefined || document.getElementById("imgInp").files[0] == null) && $scope.ReadingId == null && $scope.ReadingId == undefined) {
            resetConfirmation("El archivo es requerido");
            return false;
        }
        else {
            $('#SubmittingFormCustom').submit(function () {
                if ($('#SubmittingFormCustom').valid()) {
                    var elem = $('#SubmittingButtonCustom');
                    var text = $('#SavingLabel').val();
                    elem.html(text);
                    elem.addClass('lr-button-submitting').removeClass('btn-def');
                    elem.attr('disabled', true);
                    var fd = new FormData();
                    fd.append("ReadingId", $("[name='ReadingId']").val());
                    fd.append("Title", $("[name='Title']").val());
                    fd.append("Description", $("[name='Description']").val());
                    fd.append("Type", $("[name='Type']").val());
                    fd.append("ContentId", $("[name='ContentId']").val());
                    fd.append("SectionId", $("[name='SectionId']").val());
                    fd.append("State", $("[name='State']").val());
                    fd.append("Url", document.getElementById("imgInp").files[0]);

                    $.ajax({
                        xhr: function () {
                            var xhr = new window.XMLHttpRequest();
                            xhr.upload.addEventListener("progress", function (evt) {
                                if (evt.lengthComputable) {
                                    var percentComplete = ((evt.loaded / evt.total) * 100).toFixed(1);
                                    if (document.getElementById("imgInp").files[0] != undefined && document.getElementById("imgInp").files[0] != null) {
                                        $("#bar").css({ width: percentComplete + "%" });
                                        $("#label").html(percentComplete + "%");
                                    }
                                }
                            }, false);
                            return xhr;
                        },
                        type: 'POST',
                        url: "/web/reading/add",
                        data: fd,
                        contentType: false,
                        cache: false,
                        processData: false,
                        beforeSend: function () {
                            if (document.getElementById("imgInp").files[0] != undefined && document.getElementById("imgInp").files[0] != null) {
                                $("#progress").show();
                            }
                        },
                        success: function (result) {
                            swal({
                                title: result.title,
                                text: result.message,
                                type: "success",
                                showCancelButton: false,
                                confirmButtonColor: "#66BB6A",
                                confirmButtonText: result.ok,
                                closeOnConfirm: false
                            }, function () {
                                window.location.href = result.url2;
                            });
                        },
                        error: function (result) {
                            var elem = $('#SubmittingButtonCustom');
                            elem.addClass('btn-def').removeClass('lr-button-submitting');
                            elem.attr('disabled', false);
                            elem.html('Guardar');
                            if (document.getElementById("imgInp").files[0] != undefined && document.getElementById("imgInp").files[0] != null) {
                                $("#bar").css({ width: 0 + "%" });
                                $("#label").html(0 + "%");
                                $("#progress").hide();
                            }
                            swal({
                                title: result.responseJSON.title,
                                text: result.responseJSON.message,
                                type: "error",
                                showCancelButton: false,
                                confirmButtonColor: "#EF5350",
                                confirmButtonText: result.responseJSON.ok,
                                closeOnConfirm: false
                            });

                        },
                        complete: function () {
                            if (document.getElementById("imgInp").files[0] != undefined && document.getElementById("imgInp").files[0] != null) {
                                $("#bar").css({ width: 0 + "%" });
                                $("#label").html(0 + "%");
                                $("#progress").hide();
                            }
                        }
                    });
                } else {
                    var elem = $('#SubmittingButtonCustom');
                    elem.html("Guardar");
                    elem.addClass('btn-def').removeClass('lr-button-submitting');
                    elem.attr('disabled', false);
                }
            });
        }
    };
})
