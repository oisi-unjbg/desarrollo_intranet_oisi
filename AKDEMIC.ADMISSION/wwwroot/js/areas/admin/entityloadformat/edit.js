var FormatLoadChargeEdit = function () {
    var private = {
        objects: {}
    };
    var WholeNumberInitialValueInput = 0;
    var WholeNumberLastValueInput = 0;
    var DecimalNumberInitialValueInput = 0;
    var DecimalNumberLastValueInput = 0;
    var AmountInitialValueInput = 0;
    var AmountLastValueInput = 0;

    var data_Toogle = function () {
        if ($("#WholeNumberInitialValue").length) {
            WholeNumberInitialValueInput = $("#WholeNumberInitialValue");
        }
        if ($("#WholeNumberLastValue").length) {
            WholeNumberLastValueInput = $("#WholeNumberLastValue");
        }
        if ($("#DecimalNumberInitialValue").length) {
            DecimalNumberInitialValueInput = $("#DecimalNumberInitialValue");
        }
        if ($("#DecimalNumberLastValue").length) {
            DecimalNumberLastValueInput = $("#DecimalNumberLastValue");
        }
        if ($("#AmountInitialValue").length) {
            AmountInitialValueInput = $("#AmountInitialValue");
        }
        if ($("#AmountLastValue").length) {
            AmountLastValueInput = $("#AmountLastValue");
        }
    };

    var interactions = function () {        
        $("input[name='AmountFlag']").on('change', function () {
            var currentValue = $(this);
            data_Toogle();
            if (JSON.parse(currentValue.val().toLowerCase())) {

                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6">
                        <label class="col-form-label">Entero</label>
                        <div class="row">
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberInitialValue" class="form-control" name="WholeNumberInitialValue" min="0" value="${WholeNumberInitialValueInput != 0 ? WholeNumberInitialValueInput.val() : WholeNumberInitialValueInput}" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberLastValue" class="form-control" name="WholeNumberLastValue" min="0" value="${WholeNumberLastValueInput != 0 ? WholeNumberLastValueInput.val() : WholeNumberLastValueInput}" required>
                            </div>
                        </div>
                    </div>
                    <div class="col-6">
                        <label class="col-form-label">Decimal</label>
                        <div class="row">

                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberInitialValue" class="form-control" name="DecimalNumberInitialValue" min="0" value="${DecimalNumberInitialValueInput != 0 ? DecimalNumberInitialValueInput.val() : DecimalNumberInitialValueInput}" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberLastValue" class="form-control" name="DecimalNumberLastValue" min="0" value="${DecimalNumberLastValueInput != 0 ? DecimalNumberLastValueInput.val() : DecimalNumberLastValueInput}" required>
                            </div>
                        </div>
                    </div>
                `);
                mApp.unblock("#amount-render-div");

            } else {
                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountInitialValue" class="form-control" name="AmountInitialValue" min="0" value="${AmountInitialValueInput != 0 ? AmountInitialValueInput.val() : AmountInitialValueInput}" required>
                    </div>
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountLastValue" class="form-control" name="AmountLastValue" min="0" value="${AmountLastValueInput != 0 ? AmountLastValueInput.val() : AmountLastValueInput}" required>
                    </div>                    
                `);
                mApp.unblock("#amount-render-div");
            }

        });
    };   

    var validate = {
        edit: function () {
            $("#edit-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/formato-carga-de-archivos/editar`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {              
                            window.location.href = `/admin/formato-carga-de-archivos`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                }
            });
        }

    };



    return {
        init: function () {           
            validate.edit();                     
            interactions();           

        }
    };
}();

$(function () {
    FormatLoadChargeEdit.init();
});