var inntek_repository;
var modalActive = '';
$(document).ready(function(){
	inntek_repository = new Repository();

	// asignar evento a boton de buscar
	$(".btnBuscar").on("click", function() {
		gotoBuscar(this);
	});

	if (typeof OnStart !== 'undefined') {
		OnStart();
	}
});

function gotoBuscar(oBtn) {
	var oInput = $(oBtn.parentNode.parentElement).find('input[type="search"]')[0];
	if (oInput) {
		let f2CompDiv = getF2CompDiv();
		let width     = oBtn.parentNode.parentElement.offsetWidth;
		let position  = $(oBtn.parentNode.parentElement).position();
		let height    = oBtn.parentNode.parentElement.offsetHeight;
		let modalLeft = 0;
		let modalTop  = 0;
		if (oInput.id.indexOf('modal') === 0) {
			modalLeft = parseInt($('#'+modalActive).find('.modal-dialog').css('margin-left'));
			modalTop  = parseInt($('#'+modalActive).find('.modal-dialog').css('margin-top'))+63;
			f2CompDiv.style.zIndex = parseInt($('#' + modalActive).css('z-index'))+1;
		}
		f2CompDiv.setAttribute('input-id', oInput.id);
		f2CompDiv.setAttribute('input-value', oInput.value);
		f2CompDiv.setAttribute('input-controller', oBtn.getAttribute('controller'));
		f2CompDiv.setAttribute('input-set', oBtn.getAttribute('setinputs'));
		f2CompDiv.setAttribute('input-showcols', oBtn.getAttribute('showcols'));
		let foliocot = oBtn.getAttribute('foliocot');
		if (foliocot == undefined || foliocot == '') {
			foliocot = 0;
		}
		f2CompDiv.setAttribute('input-foliocot', foliocot);
		f2CompDiv.style.width = width+'px';
		f2CompDiv.style.left  = (position.left+modalLeft)+'px';
		f2CompDiv.style.top   = (position.top+height+modalTop)+'px';
		f2CompDiv.style.display = '';
		GetF2Listado(f2CompDiv);
	}
}

function getF2CompDiv() {
	let f2CompDiv = $('#f2CompDiv')[0];
	if (!f2CompDiv) {
		f2CompDiv = document.createElement('DIV');
		f2CompDiv.id = 'f2CompDiv';
		f2CompDiv.className = 'list-group';
		f2CompDiv.style.position = 'absolute';
		f2CompDiv.style.zIndex = '10';
		f2CompDiv.style.overflowY = "auto";
		f2CompDiv.style.display = "none";
		f2CompDiv.style.height = "42px";
		document.body.appendChild(f2CompDiv);
	}
	else {
		f2CompDiv.style.zIndex = '10';
	}

	f2CompDiv.innerHTML = '<button type="button" class="list-group-item list-group-item-action list-group-item-loading">Buscando... <div class="spinner"></div></button>';
	return f2CompDiv;
}

function GetF2Listado(f2CompDiv) {
	let inputId    = f2CompDiv.getAttribute('input-id');
	let sLike      = f2CompDiv.getAttribute('input-value');
	let controller = f2CompDiv.getAttribute('input-controller');
	let inputsSet  = f2CompDiv.getAttribute('input-set');
	let showcols   = f2CompDiv.getAttribute('input-showcols');
	let foliocot   = f2CompDiv.getAttribute('input-foliocot');
	const request  = {
		controller: controller,
		sLike: sLike,
		inputId: inputId,
		inputsSet: inputsSet,
		showcols: showcols,
		foliocot: foliocot,
	};
    inntek_repository.Items.GetSearchItems(request)
        .then(HandleF2ListadoResponse);
}

function HandleF2ListadoResponse(response) {
	let f2CompDiv = $('#f2CompDiv')[0];
	if (f2CompDiv) {
		if (response.success) {
			let inputId    = f2CompDiv.getAttribute('input-id');
			let sLike      = f2CompDiv.getAttribute('input-value');
			let controller = f2CompDiv.getAttribute('input-controller');
			let inputsSet  = f2CompDiv.getAttribute('input-set');
			let showcols   = f2CompDiv.getAttribute('input-showcols');
			if (
				true || 
				inputId == response.request.inputId &&
				sLike == response.request.sLike &&
				controller == response.request.controller &&
				inputsSet == response.request.inputsSet &&
				showcols == response.request.showcols
			) {
				let aOptions = [];
				let ntop = response.data.length;
				for (let i=0; i<ntop; i++) {
					let bntValue = ' ';
					let aAttrs = [];
					for (let iCol in response.data[i]) {
						aAttrs.push(iCol+'="'+response.data[i][iCol]+'"');
						if (showcols == iCol) {
							bntValue = response.data[i][iCol];
						}
					}
					aOptions.push(
						'<button type="button" class="list-group-item list-group-item-action" onclick="setF2Comp(this);" '+aAttrs.join(' ')+'>'+
						bntValue +
						'</button>'
					);
				}
				if (ntop == 0) {
					aOptions.push(
						'<button type="button" class="list-group-item list-group-item-action" onclick="closeF2Comp();" style="color:red;">' +
						'No se encontraron coincidencias' +
						'</button>'
					);
				}
				else {
					f2CompDiv.style.height = "205px";
				}
				
				f2CompDiv.innerHTML =
					'<svg onclick="closeF2Comp();" xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-x-circle-fill" viewBox="0 0 16 16" style="position: absolute;right: 7px;z-index: inherit;top: 6px;">'+
						'<title>Cerrar</title>'+
						'<path d="M16 8A8 8 0 1 1 0 8a8 8 0 0 1 16 0M5.354 4.646a.5.5 0 1 0-.708.708L7.293 8l-2.647 2.646a.5.5 0 0 0 .708.708L8 8.707l2.646 2.647a.5.5 0 0 0 .708-.708L8.707 8l2.647-2.646a.5.5 0 0 0-.708-.708L8 7.293z"></path>'+
					'</svg>'+
					aOptions.join('')
				;
			}
			else {
				f2CompDiv.innerHTML = '';
				f2CompDiv.style.display = 'none';
			}
		}
		else {
			f2CompDiv.innerHTML = '';
			f2CompDiv.style.display = 'none';
			alert(response.error.title+'\n'+response.error.message);
		}
	}
}
function closeF2Comp() {
	let f2CompDiv = $('#f2CompDiv')[0];
	if (f2CompDiv) {
		f2CompDiv.innerHTML = '';
		f2CompDiv.style.display = 'none';
	}
}
function setF2Comp(oOption) {
	let f2CompDiv = $('#f2CompDiv')[0];
	if (f2CompDiv) {
		let inputsSet = f2CompDiv.getAttribute('input-set').split(',');
		for (let index in inputsSet) {
			let infoInput = inputsSet[index].split('=');
			let inputId = infoInput[0];
			let attrId  = infoInput[1];
			let oInput  = $('#'+inputId);
			let attrVal = oOption.getAttribute(attrId);
			if (attrVal && oInput.length == 1) {
				oInput.val(attrVal);
			}
		}
		f2CompDiv.innerHTML = '';
		f2CompDiv.style.display = 'none';
	}
}
function gotoSave() {
	if (typeof isSavedValid !== 'undefined' && isSavedValid) {
		if (!isSavedValid()) {
			return;
		}
	}

	let save_request = {
		controller: ControllerName,
	};

	let ntop = fieldForms.length;
	for (let i = 0; i < ntop; i++) {
		let input_id_req = fieldForms[i];
		let oFForm = $('#' + input_id_req);
		if (oFForm[0] == undefined) {
			alert('No se encontró el campo: ' + labelForms[i]);
			return false;
		}
		let value = '';
		switch (oFForm.prop('tagName')) {
			case 'INPUT':
				let input_type = oFForm.prop('type');
				if (input_type == 'radio') {
					let input_name = oFForm.prop('name');
					input_id_req = input_name;
					value = $("input[name='" + input_name +"']:checked").val();
				}
				else {
					value = oFForm.val().trim();
				}
				break;
			case 'SELECT':
				value = oFForm.val();
				break;
		}
		if (oFForm.prop('required') && value === '') {
			alert('Falta asignar un valor en el campo: ' + labelForms[i]);
			return false;
		}

		save_request[input_id_req] = value;
	}

	disableWindow();
	inntek_repository.Items.Save(save_request)
		.then(HandleSaveFormResponse);
}
function HandleSaveFormResponse(response) {
	if (response.mensaje === null || response.success) {
		alert('Se grabó con éxito el registro');
		window.location.href = '/' + ControllerName + '/Index'
	}
	else {
		enableWindow();
		alert(response.error.title + '\n' + response.error.message);
	}
}
function gotoSaveModal(save_request, HandleSaveModalResponse) {
	disableWindow(true);
	inntek_repository.Items.Save(save_request)
		.then(HandleSaveModalResponse);
}
function gotoDelete(delete_request, HandleDeleteResponse) {
	disableWindow();
	inntek_repository.Items.Delete(delete_request)
		.then(HandleDeleteResponse);
}
function gotoAccept(accept_request, HandleAcceptResponse) {
	disableWindow();
	inntek_repository.Items.Accept(accept_request)
		.then(HandleAcceptResponse);
}
function disableWindow(checkModal, sTextLoading) {
	if (checkModal == undefined) { checkModal = false; }
	if (sTextLoading == undefined) { sTextLoading = ''; }
	let fullscreen = $('#fullscreen')[0];
	if (!fullscreen) {
		fullscreen = document.createElement('DIV');
		fullscreen.id = 'fullscreen';
		fullscreen.className = 'fullscreen';
		fullscreen.style.display = "none";
		fullscreen.innerHTML = '<div class="spinner-border text-primary" role="status" style="margin-top: 105px;"><span class="visually-hidden">Loading...</span></div>' +
							'<div id="lblLoading" style="margin-top: 21px;font-size: 28px;font-weight: bold;"></div>' 
		;
		document.body.appendChild(fullscreen);
	}
	fullscreen.style.zIndex = 35;
	if (checkModal) {
		fullscreen.style.zIndex = parseInt($('#' + modalActive).css('z-index')) + 1
	}
	$('#lblLoading').html(sTextLoading);
	fullscreen.style.display = '';
}
function enableWindow() {
	let fullscreen = $('#fullscreen');
	if (fullscreen.length > 0) {
		fullscreen.css('display', 'none');
		$('#lblLoading').html('');
	}
}
function OnlyNumbers(e, objInput) {
	e = (window.event) ? window.event : e;
	let key = (e.keyCode == 0) ? e.which : e.keyCode;	//codigo de tecla.
	if (key == 13 && typeof ControllerName !== 'undefined' && (ControllerName == 'ReposicionAB')) {
		if (typeof (e.preventDefault) != 'undefined') {
			e.preventDefault();
		}
		if (typeof (e.stopPropagation) != 'undefined') {
			e.stopPropagation();
		}
		if (objInput.className == 'captura-input cPPS') {
			$(objInput.parentElement.parentElement).find('.cPP').focus();
		}
		else {
			$(objInput).parent().parent().parent().next().find('input.cPPS').focus();
		}
		return;
	}
	let c = Chr(key);
	if ('0123456789'.indexOf(c) == -1) {
		e.keyCode = 0;
		if (typeof (e.preventDefault) != 'undefined') {
			e.preventDefault();
		}
		if (typeof (e.stopPropagation) != 'undefined') {
			e.stopPropagation();
		}
	}
}
function OnlyFloat(e, objInput) {
	e = (window.event) ? window.event : e;
	let key = (e.keyCode == 0) ? e.which : e.keyCode;	//codigo de tecla.
	let c = Chr(key);
	let val = $(objInput).val() + '';
	if ('.0123456789'.indexOf(c) == -1 || (val.indexOf('.') != -1 && c == '.')) {
		e.keyCode = 0;
		if (typeof (e.preventDefault) != 'undefined') {
			e.preventDefault();
		}
		if (typeof (e.stopPropagation) != 'undefined') {
			e.stopPropagation();
		}
	}
}
function checkCharacter(e, objInput) {
	e = (window.event) ? window.event : e;
	let key = (e.keyCode == 0) ? e.which : e.keyCode;	//codigo de tecla.
	if (key == 13) {
		if (typeof (e.preventDefault) != 'undefined') {
			e.preventDefault();
		}
		if (typeof (e.stopPropagation) != 'undefined') {
			e.stopPropagation();
		}
		$(objInput).blur();
	}
}
function selectAllInputText(objInput) {
	$(objInput).select();
}
function Chr(AsciiNum) {
	return String.fromCharCode(AsciiNum)
}
function pformatDateTime(fecha, sFormat) {
	if ((fecha + '').indexOf('0001-01-01') === 0 || (fecha + '').indexOf('1900-01-01') === 0) {
		return '';
	}
	else {
		if ((fecha + '').indexOf('T') != -1) {
			let aTmp = (fecha + '').split('T');
			fecha = aTmp[0];
		}
		return formatDateTime(fecha, sFormat);
	}
}

/* PAGINATE */
let tableRows;
let itemsPerPage   = 20; // Change this value to adjust items per page
let maxPagesToShow =  5; // Adjust this value to change the number of pagination links shown
let totalPages;
let currentPage = 1;
function tbPaginate(id_table) {
	let table = document.getElementById(id_table);
	if (table) {
		tableRows = table.getElementsByTagName('tbody');
		totalPages = Math.ceil(tableRows.length / itemsPerPage);
		displayPage(currentPage);
	}
}
// Function to display the specified page
function displayPage(page) {
	if (!tableRows) { return; }

	const startIndex = (page - 1) * itemsPerPage;
	const endIndex = Math.min(startIndex + itemsPerPage, tableRows.length);

	for (let i = 0; i < tableRows.length; i++) {
		if (i >= startIndex && i < endIndex) {
			tableRows[i].style.display = '';
		} else {
			tableRows[i].style.display = 'none';
		}
	}
}

// Function to generate pagination links
function generatePagination(id_pagination) {
	const pagination = document.getElementById(id_pagination);
	if (!pagination || !tableRows) { return; }
	pagination.innerHTML = '';

	let startPage = Math.max(1, currentPage - Math.floor(maxPagesToShow / 2));
	let endPage = Math.min(startPage + maxPagesToShow - 1, totalPages);

	if (endPage - startPage + 1 < maxPagesToShow) {
		startPage = Math.max(1, endPage - maxPagesToShow + 1);
	}

	for (let i = startPage; i <= endPage; i++) {
		const li = document.createElement('li');
		const link = document.createElement('a');
		link.textContent = i;
		link.addEventListener('click', function () {
			currentPage = i;
			displayPage(currentPage);
			highlightCurrentPage(id_pagination);
		});
		li.appendChild(link);
		pagination.appendChild(li);
	}
	
	highlightCurrentPage(id_pagination);
}

// Function to highlight the current page link
function highlightCurrentPage(id_pagination) {
	const paginationLinks = document.querySelectorAll('#' + id_pagination +' li');
	paginationLinks.forEach((link, index) => {
		let liPage = parseInt(link.innerHTML.replace('<a>', '').replace('</a>', ''));
		if (liPage === currentPage) {
			link.classList.add('active');
		} else {
			link.classList.remove('active');
		}
	});
}

// Event listener for next page button
function paginationNextPage(objButton) {
	if (currentPage < Math.ceil(tableRows.length / itemsPerPage)) {
		currentPage++;
		displayPage(currentPage);
		generatePagination(objButton.getAttribute('id_pagination'));
	}
}

// Event listener for previous page button
function paginationPrevPage(objButton) {
	if (currentPage > 1) {
		currentPage--;
		displayPage(currentPage);
		generatePagination(objButton.getAttribute('id_pagination'));
	}
}

// Event listener for first page button
function paginationFirstPage(objButton) {
	currentPage = 1;
	displayPage(currentPage);
	generatePagination(objButton.getAttribute('id_pagination'));
}

// Event listener for last page button
function navigationLastPage(objButton) {
	currentPage = Math.ceil(tableRows.length / itemsPerPage);
	displayPage(currentPage);
	generatePagination(objButton.getAttribute('id_pagination'));
}
/* END PAGINATE */