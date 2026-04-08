var InitApp = function () {
    var IsDefinedCheckbox = {
        Init: function () {
            $("#isIndefined").bootstrapSwitch({
                onText: 'Si',
                offText: 'No',
                state: $("#input-EndDate").val() == "" || $("#input-EndDate").val() == "Indefinida",
                onSwitchChange: function (event, state) {
                    if (state) {
                        $("#EndDate").val('Indefinida').attr("disabled", true);
                    } else {
                        var d = new Date();

                        var month = d.getMonth() + 1;
                        var day = d.getDate();

                        var output =
                            (day < 10 ? '0' : '') + day + '/' +
                            (month < 10 ? '0' : '') + month + '/' +
                            d.getFullYear();
                        $("#EndDate").val($("#input-EndDate").val() == "" || $("#input-EndDate").val() == "Indefinida" ? output : $("#input-EndDate").val()).attr("disabled", false);
                    }
                }
            });
        },
    };
    var IsUrlCheckbox = {
        Init: function () {
            $("#IsUrl").bootstrapSwitch({
                onText: 'Si',
                offText: 'No',
                //state: $("#input-isUrl").val() == "",
                onSwitchChange: function (event, state) {
                    if (state) {
                        $("#urlfile").show();
                        $("#file--input").hide();
                    } else {
                        $("#urlfile").hide();
                        $("#file--input").show();
                    }
                }
            });
        },
    };
    var SelectType = {
        Init: function () {
            $.ajax({
                url: (`/convenios/getType`).proto().parseURL()
            }).done(function (data) {
                $("#Type").select2({
                    data: data.items,
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un tipo"
                }).select2();
                if ($('#input-Type').val() != "") {
                    $("#Type").val($('#input-Type').val().split(","));
                    $("#Type").trigger('change');
                }
            });

            //$("#CareerId").select2({
            //    disabled: true,
            //    placeholder: "Seleccione carrera"
            //});

            //$("#FacultyId").on("change", function () {
            //    var facultyId = $(this).val();
            //    if (facultyId != null && facultyId != undefined && facultyId != "") {
            //        $.ajax({
            //            url: `/carreras/get?fid=${facultyId}`
            //        })
            //            .done(function (e) {
            //                $("#CareerId").empty();
            //                $("#CareerId").select2({
            //                    data: e.items,
            //                    disabled: false,
            //                    placeholder: "Seleccione carrera"
            //                });
            //                $("#CareerId").val($("#career_input").val()).trigger("change");
            //            })
            //    }
               
            //})

            $.ajax({
                url: "/facultades/get"
            })
                .done(function (data) {
                    $("#FacultyIds").select2({
                        data: data.items,
                        placeholder: "Seleccione facultad"
                    })
                    $("#FacultyIds").val(FacultiesIds).trigger("change");
                })
        },
    };
    var IFormFile = {
        Init: function () {
            $('#File').bind('change', function () {
                if (this.files[0].size >= (1024 * 1024 * 50)) {
                    this.files[0] = null;
                    $('.custom-file-label').text("Seleccione un archivo");
                    $(this).val('');
                    toastr.error("Tamaño máximo de archivo 50 Mb", _app.constants.toastr.title.error);
                }
            });
        }
    }

    return {
        init: function () {
            // if ($('#input-CarrerId').val() != "") {
            //     SelectCarrer.Init();
            // }
            // else {
            //     $("#CarrerId").select2();
            // }
            IsDefinedCheckbox.Init();
            IsUrlCheckbox.Init();
            SelectType.Init();

            $("#StartDate").datepicker({
                //todayBtn:  1,
                autoclose: true,
            }).on('changeDate', function (selected) {
                var minDate = new Date(selected.date.valueOf());
                var dd = minDate.getDate();
                var mm = minDate.getMonth() + 1; //January is 0!
                var yyyy = minDate.getFullYear();
                if (dd < 10) {
                    dd = '0' + dd;
                }
                if (mm < 10) {
                    mm = '0' + mm;
                }
                $('#EndDate').val(dd + '/' + mm + '/' + yyyy);
                $('#EndDate').datepicker('setStartDate', minDate);
            });
            $("#EndDate").datepicker().on('changeDate', function (selected) {
                var minDate = new Date(selected.date.valueOf());
                $('#StartDate').datepicker('setEndDate', minDate);
            });

            if ($('#Id').val() != "") {
                var selected = $("#StartDate").val();
                $('#EndDate').datepicker('setStartDate', selected);
            }

            $("#ResolutionDate").datepicker({
                dateFormat: 'dd/mm/yy'
            });




            IFormFile.Init();
            $(".btn-form-save").on('click', function () {
                var form = $("#agreementForm");


                if (form.valid()) {
                    $(this).addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    form.submit();
                }
            });
            $('.btn-download-document').on("click", function () {
                var id = $(this).data("id");
                var url = `/descargar/convenios/archivo/${id}`;
                window.open(url, "_blank");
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
        }
    };
}();


$(function () {
    InitApp.init();
});