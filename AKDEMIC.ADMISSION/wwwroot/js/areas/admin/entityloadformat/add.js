var FormatLoadChargeAdd = function () {
    var private = {
        objects: {}
    };

    var interactions = function () {
        $("input[name='AmountFlag']").on('change', function () {
            var currentValue = $(this);
            if (JSON.parse(currentValue.val().toLowerCase())) {

                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6">
                        <label class="col-form-label">Entero</label>
                        <div class="row">
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberInitialValue" class="form-control" name="WholeNumberInitialValue" min="0" value="0" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberLastValue" class="form-control" name="WholeNumberLastValue" min="0" value="0" required>
                            </div>
                        </div>
                    </div>
                    <div class="col-6">
                        <label class="col-form-label">Decimal</label>
                        <div class="row">

                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberInitialValue" class="form-control" name="DecimalNumberInitialValue" min="0" value="0" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberLastValue" class="form-control" name="DecimalNumberLastValue" min="0" value="0" required>
                            </div>
                        </div>
                    </div>
                `);
                mApp.unblock("#amount-render-div");

            } else {
                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountInitialValue" class="form-control" name="AmountInitialValue" min="0" value="0" required>
                    </div>
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountLastValue" class="form-control" name="AmountLastValue" min="0" value="0" required>
                    </div>                    
                `);
                mApp.unblock("#amount-render-div");
            }

        });
    };

    var validate = {
        add: function () {
            $("#add-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/formato-carga-de-archivos/agregar`.proto().parseURL(),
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
            validate.add();
            interactions();

        }
    };
}();

$(function () {
    FormatLoadChargeAdd.init();
});