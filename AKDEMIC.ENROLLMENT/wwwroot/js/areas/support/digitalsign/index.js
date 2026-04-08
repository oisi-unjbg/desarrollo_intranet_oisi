var downloadCheck = 0;
var counter = 10;
var checkTime = 2000;

jQuery(document).ready(function () {

	var currentFile = document.location.pathname.match(/[^\/]+$/)[0];
	var filenameUp = "";

	setCarouselHeight('#carousel');
	// MAIN WINDOW --------------------------------------------------------------- \/
	jQuery("#trial").on("click", function (e) {
		window.location = "sign.php";
		window.focus();
	});

	jQuery("#api").on("click", function () {
		window.location = "api.php";
		window.focus();
	});

	// MAIN WINDOW --------------------------------------------------------------- /\

	// SIGN WINDOW --------------------------------------------------------------- \/

	var files = "";

	if (jQuery(".bit4id-signReq").length) {
		if (mobileAndTabletcheck()) {
			jQuery(".platformMessage").show(0);
		}
	}

	jQuery(".helpDiv").on("click", function () {
		downloadCheck = 1;
		downloadClient("helpdiv");
		window.focus();
	});

	jQuery("#fileselectInputLocal").on("change", function (event) {
		jQuery("#fileselectInputRemote").val("");

		var control = document.getElementById("fileselectInputLocal");
		var blob = control.files[0];

		files = event.target.files;

		jQuery(".bit4id-signReq").empty();
		jQuery("#localInputText").val(control.files[0].name);
		filenameUp = control.files[0].name;

		var signReq = "";

		var fileReader = new FileReader();
		fileReader.onloadend = function (e) {
			var arr = (new Uint8Array(e.target.result)).subarray(0, 4);
			var header = "";
			for (var i = 0; i < arr.length; i++) {
				header += arr[i].toString(16);
			}

			switch (header) {
				case "25504446":
					signReq += '<div style="visibility:hidden" class="bit4id-signatureType">PAdES</div>';
					signReq += '<div style="visibility:hidden" class="bit4id-page">0</div>';
					// signReq += '<div style="visibility:hidden" class="bit4id-editimage">YES</div>';
					signReq += '<div style="visibility:hidden" class="bit4id-reason">Digitally signed by www.4identity.eu</div>'
					signReq += '<div style="visibility:hidden" class="bit4id-editimage">YES</div>';
					signReq += '<div style="visibility:hidden" class="bit4id-editpagepos">YES</div>';
					signReq += '<div class="bit4id-paragraphFormat">[{"font":["Universal-Bold",11],"align":"right","format":["Firmado por $(CN)s","Firma realizada desde:","https://www.4identity.eu"]}]</div>';
					signReq += '<div style="visibility:hidden" class="bit4id-image">https://www.4identity.eu/img/Bit4id.png</div>';
					signReq += '<div style="visibility:hidden" class="bit4id-position">[400,5,600,50]</div>';
					break;
				case "3c3f786d":
					signReq += '<div style="visibility:hidden" class="bit4id-signatureType">XAdES</div>';
					break;
				default:
					signReq += '<div style="visibility:hidden" class="bit4id-signatureType">CAdES</div>';
					break;

			}
			//signReq += '<div style="visibility:hidden" class="bit4id-documentName">'+control.files[0].name.split(".")[0]+'</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-documentName">' + control.files[0].name + '</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-documentID">local</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-localFile">YES</div>';

			jQuery(".bit4id-signReq").html(signReq);

		};
		fileReader.readAsArrayBuffer(blob);
	});

	jQuery("#fileselectInputRemote").on("input", function () {
		files = "";
		jQuery("#fileselectInputLocal").wrap('<form>').closest('form').get(0).reset();
		jQuery("#fileselectInputLocal").unwrap();
		jQuery('.btn-file :file').parents('.input-group').find(':text').val("");

		var stringUrl = jQuery("#fileselectInputRemote").val().split("/");
		var fileName = stringUrl[stringUrl.length - 1].split(".");
		filenameUp = fileName[0] + "." + fileName[1];
		jQuery(".bit4id-signReq").empty();

		var signReq = "";

		signReq += '<div style="visibility:hidden" class="bit4id-documentName">' + fileName[0] + "." + fileName[1] + '</div>';
		signReq += '<div style="visibility:hidden" class="bit4id-documentID">remote</div>';
		signReq += '<div style="visibility:hidden" class="bit4id-document">' + jQuery("#fileselectInputRemote").val() + '</div>';
		signReq += '<div style="visibility:hidden" class="bit4id-localFile">NO</div>';
		// signReq += '<div style="visibility:hidden" class="bit4id-tsUrl">https://tsa.uanataca.com/tsa/tss01</div>';
		signReq += '<div style="visibility:hidden" class="bit4id-bundle">NO</div>';

		if (fileName[1] == "pdf" || fileName[1] == "PDF") {
			signReq += '<div style="visibility:hidden" class="bit4id-signatureType">PAdES</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-page">0</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-editimage">YES</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-reason">Digitally signed by www.4identity.eu</div>'
			signReq += '<div style="visibility:hidden" class="bit4id-page">0</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-editpagepos">YES</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-position">[400,5,600,50]</div>';
			signReq += '<div class="bit4id-paragraphFormat">[{"font":["Universal-Bold",11],"align":"right","format":["Firmado por $(CN)s","Firma realizada desde:"," https://www.4identity.eu"]}]</div>';
			signReq += '<div style="visibility:hidden" class="bit4id-image">https://www.4identity.eu/img/Bit4id.png</div>';
		}
		else if (fileName[1] == "xml" || fileName[1] == "XML") {
			signReq += '<div style="visibility:hidden" class="bit4id-signatureType">XAdES</div>';
		}
		else if (fileName[1] == "xlsx" || fileName[1] == "XLSX") {
			signReq += '<div style="visibility:hidden" class="bit4id-signatureType">XAdES</div>';
		}
		else {
			signReq += '<div style="visibility:hidden" class="bit4id-signatureType">CAdES</div>';
		}

		jQuery(".bit4id-signReq").html(signReq);
	});

	jQuery(".bit4id-sign").on("click", ".bit4-link", function (event) {
		event.stopPropagation();
		event.preventDefault();

		if (files == "" && jQuery("#fileselectInputRemote").val() == "") {
			alert(jQuery(".alertNoInputMessage").html());
			return;
		}

		jQuery(this).attr("disabled", "disabled");

		if (jQuery(".bit4id-documentID").html() == "local") {

			jQuery("#fileInputs").slideUp(400, fileInputCallback);
			jQuery("#fileLoading").slideDown();

			var data = new FormData();
			jQuery.each(files, function (key, value) {
				data.append(key, value);
			});

			jQuery.post("support/filename.php", { filename: filenameUp });

			jQuery.ajax({
				url: 'support/fileup.php?files',
				type: 'POST',
				data: data,
				cache: false,
				dataType: 'json',
				processData: false, // Don't process the files
				contentType: false, // Set content type to false as jQuery will tell the server its a query string request
				success: function (data, textStatus, jqXHR) {
					if (typeof data.error === 'undefined') {
						// Success so call function to process the form


						var stringUrl = data.fileUrl.split("/");
						var fileName = stringUrl[stringUrl.length - 1].split(".");

						var signReq = "";
						signReq += '<div style="visibility:hidden" class="bit4id-documentName">' + fileName[0] + "." + fileName[1] + '</div>';
						signReq += '<div style="visibility:hidden" class="bit4id-documentID">remote</div>';
						signReq += '<div style="visibility:hidden" class="bit4id-document">' + data.fileUrl + '</div>';
						signReq += '<div style="visibility:hidden" class="bit4id-localFile">NO</div>';
						// signReq += '<div style="visibility:hidden" class="bit4id-tsUrl">https://tsa.uanataca.com/tsa/tss01</div>';
						signReq += '<div style="visibility:hidden" class="bit4id-bundle">NO</div>';
						signReq += '<div style="visibility:hidden" class="bit4id-signatureType">' + jQuery(".bit4id-signatureType").html() + '</div>';

						if (fileName[1] == "pdf" || fileName[1] == "PDF") {
							signReq += '<div style="visibility:hidden" class="bit4id-page">0</div>';
							signReq += '<div style="visibility:hidden" class="bit4id-editimage">YES</div>';
							signReq += '<div style="visibility:hidden" class="bit4id-reason">Digitally signed by www.4identity.eu</div>'
							signReq += '<div style="visibility:hidden" class="bit4id-page">0</div>';
							signReq += '<div style="visibility:hidden" class="bit4id-editpagepos">YES</div>';
							signReq += '<div class="bit4id-paragraphFormat">[{"font":["Universal-Bold",11],"align":"right","format":["Firmado por $(CN)s","Firma realizada desde:","https://www.4identity.eu"]}]</div>';
							signReq += '<div class="bit4id-position">[400,5,600,50]</div>';
							signReq += '<div style="visibility:hidden" class="bit4id-image">https://www.4identity.eu/img/Bit4id.png</div>';


						}


						jQuery(".bit4id-signReq").empty().html(signReq);
						window.location.href = jQuery(".bit4-link").attr("href");
						setTimeout(ArrowCallback, 2000);
						setTimeout(function () { downloadClient("error"); }, counter * checkTime + 100);
					}
					else {
						// Handle errors here
					}
				},
				error: function (jqXHR, textStatus, errorThrown) {

				}
			});

		}
		else {
            jQuery.post("soporte/firma-digital/filename", { filename: filenameUp });
			window.location.href = jQuery(".bit4-link").attr("href");
			setTimeout(ArrowCallback, 2000);
			setTimeout(function () { downloadClient("error"); }, counter * checkTime + 100);
		}

		$('#bit4id-status').bind('DOMSubtreeModified', function () {
			var channelstatus = this.innerHTML;
			if (channelstatus != "connected") {
                window.location.replace("/soporte/firma-digital/landing");
			}
			else {
				//other errors
			}
		});

	});

	jQuery(".refreshBtn").on("click", function () {
		location.reload();
	});

	// SIGN WINDOW --------------------------------------------------------------- /\

	// API WINDOW ---------------------------------------------------------------- \/

	if (currentFile == "api.php") {

		jQuery.validator.setDefaults({
			success: "valid"
		});
		var form = jQuery("#APIForm");

		jQuery(".apiSuccessText").css("margin-top", form.height() / 2 - jQuery(".apiSuccessText").height());

		form.validate();
		jQuery("#formBtn").click(function () {
			if (form.valid()) {
				var datastring = form.serialize();
				datastring = datastring.replace("%40", "@@");
				datastring = datastring.replace("%2B", "+");

				var success = false;

				jQuery.ajax({
					type: "POST",
					url: 'support/mail.php',
					dataType: 'json',
					data: datastring,
					async: false,
					timeout: 3000,
					success: function (obj, textstatus) {
						if (obj.result == "ok") {
							success = true;
						}
					},
					error: function (jqXHR, textStatus, errorThrown) {
						if (textStatus == "timeout") {
							alert(jQuery(".ajaxTimeoutMessage").html());
						}
					}
				});
				if (success) { //AND THIS CHANGED
					window.location.href = jQuery(".urlAPIFile").html();
					// window.open( jQuery(".urlAPIFile").html() );
					// window.focus();
					jQuery("#formBtn").attr("disabled", "disabled");
					jQuery("#APIForm").slideUp(400, apiSwitch);
				}
			}
		});
	}

	// API WINDOW ---------------------------------------------------------------- /\
});

var flickCount = 0;
var flickTime = 500;
var arrow;

function ArrowCallback() // CALLBACK FOR THE ARROW ON THE SIGN WINDOW / SIGN WINDOW
{
	if (jQuery("#bit4id-status").html() != "connected") {
		counter--;
		if (counter == 01) {
			jQuery(".errormessage").slideDown(5);
			downloadCheck = 1;
		}
		else {
			setTimeout(ArrowCallback, checkTime);
		}
	}
	else {
		jQuery("#fileLoading").slideUp();
		if (navigator.appVersion.indexOf("Win") != -1 || navigator.appVersion.indexOf("X11") != -1 || navigator.appVersion.indexOf("Linux") != -1) {
			arrow = jQuery("#arrow");
		}
		else if (navigator.appVersion.indexOf("Mac") != -1) {
			arrow = jQuery("#arrowUp");
		}
		arrow.fadeIn(flickTime, ArrowFlicker);
	}
}

var fileInputCallback = function () {
	jQuery("#fileLoading").slideDown("3");
};

var ArrowFlicker = function () // FUNCTION TO FLICK THE ARROW / SIGN WINDOW
{
	if (flickCount < 21) {
		if (flickCount % 2 == 0) {
			arrow.fadeOut(flickTime, ArrowFlicker);
		} else {
			arrow.fadeIn(flickTime, ArrowFlicker);
		}
		flickCount++;
	}
};

var apiSwitch = function () {
	jQuery(".apiSuccess").slideDown();
	// jQuery(".apiSuccess2").slideDown();
};

function mobileAndTabletcheck() // SIGN WINDOW, CHECK IF MOBILE TO DISPLAY A MESSAGE / SIGN WINDOW
{
	var check = false;
	(function (a) { if (/(android|bb\d+|meego).+mobile|avantgo|bada\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|iris|kindle|lge |maemo|midp|mmp|mobile.+firefox|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\/|plucker|pocket|psp|series(4|6)0|symbian|treo|up\.(browser|link)|vodafone|wap|windows ce|xda|xiino|android|ipad|playbook|silk/i.test(a) || /1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\-(n|u)|c55\/|capi|ccwa|cdm\-|cell|chtm|cldc|cmd\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\-s|devi|dica|dmob|do(c|p)o|ds(12|\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\-|_)|g1 u|g560|gene|gf\-5|g\-mo|go(\.w|od)|gr(ad|un)|haie|hcit|hd\-(m|p|t)|hei\-|hi(pt|ta)|hp( i|ip)|hs\-c|ht(c(\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\-(20|go|ma)|i230|iac( |\-|\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\/)|klon|kpt |kwc\-|kyo(c|k)|le(no|xi)|lg( g|\/(k|l|u)|50|54|\-[a-w])|libw|lynx|m1\-w|m3ga|m50\/|ma(te|ui|xo)|mc(01|21|ca)|m\-cr|me(rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\-2|po(ck|rt|se)|prox|psio|pt\-g|qa\-a|qc(07|12|21|32|60|\-[2-7]|i\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\-|oo|p\-)|sdk\/|se(c(\-|0|1)|47|mc|nd|ri)|sgh\-|shar|sie(\-|m)|sk\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\-|v\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\-|tdg\-|tel(i|m)|tim\-|t\-mo|to(pl|sh)|ts(70|m\-|m3|m5)|tx\-9|up(\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\-|your|zeto|zte\-/i.test(a.substr(0, 4))) check = true })(navigator.userAgent || navigator.vendor || window.opera);
	return check;
}

function setCarouselHeight(id) // API WINDOW, COMMENT CAROUSEL / CLIENT WINDOW
{
	var slideHeight = [];
	jQuery(id + ' .item').each(function () {
		// add all slide heights to an array
		slideHeight.push(jQuery(this).height());
	});

	// find the tallest item
	max = Math.max.apply(null, slideHeight);

	// set the slide's height
	jQuery(id + ' .carousel-content').each(function () {
		jQuery(this).css('height', max + 'px');
	});
}

function downloadClient(asdf) {
	if (downloadCheck == 1) {
		downloadCheck = 0;
		if (navigator.appVersion.indexOf("Mac") != -1) {
			window.location.href = "files/4identity.pkg";
		}
		else if (navigator.appVersion.indexOf("Win") != -1) {
			window.location.href = "files/4identity-csp.exe";
		}
		else {
			alert(jQuery(".alertNoOSVersion").html());
		}
	}
}