namespace N30N {
// Language order follows Language.Codes. Keep punctuation and spacing in fragments.
static class W {
    static string Pick(string de,string en,string fr,string es,string nl,string ru,string zh) {
        switch(Language.Code){
            case "de":return de;
            case "fr":return fr;
            case "es":return es;
            case "nl":return nl;
            case "ru":return ru;
            case "zh":return zh;
            default:return en;
        }
    }
    internal static string NewFolder => Pick(
        "Neuer Ordner",
        "New folder",
        "Nouveau dossier",
        "Nueva carpeta",
        "Nieuwe map",
        "Новая папка",
        "新建文件夹");
    internal static string DeletePrompt => Pick(
        "Löschen …",
        "Delete …",
        "Supprimer …",
        "Eliminar …",
        "Verwijderen …",
        "Удалить …",
        "删除…");
    internal static string Restore => Pick(
        "Zurückholen",
        "Restore",
        "Restaurer",
        "Restaurar",
        "Herstellen",
        "Вернуть",
        "还原");
    internal static string UndoHint => Pick(
        "Letzte Löschung in diesem Ordner rückgängig machen",
        "Undo the last deletion in this folder",
        "Annuler la dernière suppression dans ce dossier",
        "Deshacer la última eliminación en esta carpeta",
        "Laatste verwijdering in deze map ongedaan maken",
        "Отменить последнее удаление в этой папке",
        "撤销此文件夹中的上一次删除");
    internal static string OpenFolder => Pick(
        "Ordner öffnen",
        "Open folder",
        "Ouvrir le dossier",
        "Abrir carpeta",
        "Map openen",
        "Открыть папку",
        "打开文件夹");
    internal static string CopyPC => Pick(
        "Auf den PC kopieren",
        "Copy to PC",
        "Copier vers le PC",
        "Copiar al PC",
        "Naar pc kopiëren",
        "Копировать на ПК",
        "复制到电脑");
    internal static string CopyFrame => Pick(
        "Auf die Frame kopieren",
        "Copy to Frame",
        "Copier vers le Frame",
        "Copiar a Frame",
        "Naar Frame kopiëren",
        "Копировать на Frame",
        "复制到 Frame");
    internal static string NewPrompt => Pick(
        "Neuer Ordner …",
        "New folder …",
        "Nouveau dossier …",
        "Nueva carpeta …",
        "Nieuwe map …",
        "Новая папка …",
        "新建文件夹…");
    internal static string NewKey => Pick(
        "Strg+Umschalt+N",
        "Ctrl+Shift+N",
        "Ctrl+Maj+N",
        "Ctrl+Mayús+N",
        "Ctrl+Shift+N",
        "Ctrl+Shift+N",
        "Ctrl+Shift+N");
    internal static string DeleteKey => Pick(
        "Entf",
        "Del",
        "Suppr",
        "Supr",
        "Del",
        "Del",
        "Delete");
    internal static string UndoPrompt => Pick(
        "Letzte Löschung zurückholen …",
        "Undo last deletion …",
        "Annuler la dernière suppression …",
        "Deshacer última eliminación …",
        "Laatste verwijdering ongedaan maken …",
        "Отменить последнее удаление …",
        "撤销上一次删除…");
    internal static string UndoKey => Pick(
        "Strg+Z",
        "Ctrl+Z",
        "Ctrl+Z",
        "Ctrl+Z",
        "Ctrl+Z",
        "Ctrl+Z",
        "Ctrl+Z");
    internal static string Refresh => Pick(
        "Aktualisieren",
        "Refresh",
        "Actualiser",
        "Actualizar",
        "Vernieuwen",
        "Обновить",
        "刷新");
    internal static string Cancel => Pick(
        "Abbrechen",
        "Cancel",
        "Annuler",
        "Cancelar",
        "Annuleren",
        "Отмена",
        "取消");
    internal static string Create => Pick(
        "Erstellen",
        "Create",
        "Créer",
        "Crear",
        "Maken",
        "Создать",
        "创建");
    internal static string ReplaceQuestion => Pick(
        "Datei ersetzen?",
        "Replace file?",
        "Remplacer le fichier ?",
        "¿Reemplazar archivo?",
        "Bestand vervangen?",
        "Заменить файл?",
        "替换文件？");
    internal static string Exists => Pick(
        "Diese Datei ist am Ziel schon vorhanden.\n\n",
        "This file already exists at the destination.\n\n",
        "Ce fichier existe déjà à destination.\n\n",
        "Este archivo ya existe en el destino.\n\n",
        "Dit bestand bestaat al op de bestemming.\n\n",
        "В месте назначения уже есть такой файл.\n\n",
        "目标位置已有此文件。\n\n");
    internal static string ReplaceWarning => Pick(
        "\n\nBeim Ersetzen geht die bisherige Version verloren. Überspringen behält sie. Abbrechen beendet den Kopiervorgang.",
        "\n\nReplace discards the old version. Skip keeps it. Cancel stops the transfer.",
        "\n\nRemplacer efface l’ancienne version. Ignorer la conserve. Annuler arrête la copie.",
        "\n\nReemplazar elimina la versión anterior. Omitir la conserva. Cancelar detiene la copia.",
        "\n\nVervangen wist de oude versie. Overslaan behoudt deze. Annuleren stopt het kopiëren.",
        "\n\nПри замене старая версия будет потеряна. «Пропустить» сохранит её. «Отмена» остановит копирование.",
        "\n\n替换将丢弃旧版本。跳过将保留旧版本。取消将停止复制。");
    internal static string Replace => Pick(
        "Ersetzen",
        "Replace",
        "Remplacer",
        "Reemplazar",
        "Vervangen",
        "Заменить",
        "替换");
    internal static string Skip => Pick(
        "Überspringen",
        "Skip",
        "Ignorer",
        "Omitir",
        "Overslaan",
        "Пропустить",
        "跳过");
    internal static string Created => Pick(
        "Ordner erstellt   ·   ",
        "Folder created   ·   ",
        "Dossier créé   ·   ",
        "Carpeta creada   ·   ",
        "Map gemaakt   ·   ",
        "Папка создана   ·   ",
        "已创建文件夹   ·   ");
    internal static string RestoreQuestion => Pick(
        "Letzte Löschung zurückholen?",
        "Undo last deletion?",
        "Annuler la dernière suppression ?",
        "¿Deshacer la última eliminación?",
        "Laatste verwijdering ongedaan maken?",
        "Отменить последнее удаление?",
        "撤销上一次删除？");
    internal static string TrashQuestion => Pick(
        "In den N30N-Papierkorb verschieben?",
        "Move to N30N trash?",
        "Déplacer dans la corbeille N30N ?",
        "¿Mover a la papelera de N30N?",
        "Naar de N30N-prullenbak verplaatsen?",
        "Переместить в корзину N30N?",
        "移至 N30N 回收站？");
    internal static string PC => Pick(
        "Dieser PC",
        "This PC",
        "Ce PC",
        "Este PC",
        "Deze pc",
        "Этот ПК",
        "此电脑");
    internal static string Protected => Pick(
        "Vorhandene Namen bleiben geschützt.",
        "Existing items will not be overwritten.",
        "Les éléments existants ne seront pas écrasés.",
        "No se sobrescribirán los elementos existentes.",
        "Bestaande items blijven behouden.",
        "Существующие файлы не будут заменены.",
        "不会覆盖现有项目。");
    internal static string MoveWarning => Pick(
        "Ordner werden mit ihrem gesamten Inhalt verschoben. Zurückholen ist hier möglich.",
        "Folders move with all their contents. You can restore them here.",
        "Les dossiers sont déplacés avec tout leur contenu. Vous pourrez les restaurer ici.",
        "Se moverán las carpetas con todo su contenido. Podrás restaurarlas aquí.",
        "Mappen worden met alle inhoud verplaatst. Je kunt ze hier herstellen.",
        "Папки перемещаются со всем содержимым. Здесь их можно вернуть.",
        "文件夹及其全部内容都将移入回收站，可在此还原。");
    internal static string Selected => Pick(
        " ausgewählt\n",
        " selected\n",
        " élément(s) sélectionné(s)\n",
        " elemento(s) seleccionado(s)\n",
        " geselecteerd\n",
        " выбрано\n",
        " 项已选中\n");
    internal static string FolderTag => Pick(
        "[Ordner]  ",
        "[Folder]  ",
        "[Dossier]  ",
        "[Carpeta]  ",
        "[Map]  ",
        "[Папка]  ",
        "[文件夹]  ");
    internal static string Delete => Pick(
        "Löschen",
        "Delete",
        "Supprimer",
        "Eliminar",
        "Verwijderen",
        "Удалить",
        "删除");
    internal static string Restored => Pick(
        " zurückgeholt.",
        " restored.",
        " élément(s) restauré(s).",
        " elemento(s) restaurado(s).",
        " hersteld.",
        " восстановлено.",
        " 项已还原。");
    internal static string Trashed => Pick(
        " im N30N-Papierkorb. Über „Zurückholen“ wiederherstellen.",
        " in N30N trash. Use Restore to recover.",
        " dans la corbeille N30N. Cliquez sur Restaurer.",
        " en la papelera de N30N. Usa Restaurar para recuperarlos.",
        " in de N30N-prullenbak. Klik op Herstellen om ze terug te zetten.",
        " в корзине N30N. Нажмите «Вернуть» для восстановления.",
        " 项已移入 N30N 回收站。点击“还原”即可恢复。");
    internal static string Review => Pick(
        "Vorgang unterbrochen. Inhalt vor einem neuen Versuch prüfen.",
        "Interrupted. Check the contents before retrying.",
        "Opération interrompue. Vérifiez le contenu avant de réessayer.",
        "Operación interrumpida. Revisa el contenido antes de reintentar.",
        "Onderbroken. Controleer de inhoud en probeer het opnieuw.",
        "Операция прервана. Проверьте содержимое перед повтором.",
        "操作中断。请先检查内容再重试。");
    internal static string Reconnect => Pick(
        "Bitte erneut verbinden",
        "Please reconnect",
        "Veuillez vous reconnecter",
        "Vuelve a conectar",
        "Opnieuw verbinden",
        "Подключитесь снова",
        "请重新连接");
    internal static string MissingUSB => Pick(
        "Windows meldet keine Frame am USB-Anschluss.",
        "Windows sees no Frame on USB.",
        "Windows ne détecte aucun Frame en USB.",
        "Windows no detecta Frame por USB.",
        "Windows ziet geen Frame via USB.",
        "Windows не видит Frame по USB.",
        "Windows 未检测到通过 USB 连接的 Frame。");
    internal static string LongExplorer => Pick(
        "Pfad für Explorer zu lang. Bitte in die linke Liste ziehen.",
        "Path too long for Explorer. Drag to the left pane.",
        "Chemin trop long pour l’Explorateur. Faites glisser vers la liste de gauche.",
        "Ruta demasiado larga para el Explorador. Arrastra a la lista izquierda.",
        "Pad te lang voor Verkenner. Sleep naar de linkerlijst.",
        "Слишком длинный путь для Проводника. Перетащите в левый список.",
        "路径对资源管理器而言过长。请拖到左侧列表。");
    internal static string Unavailable => Pick(
        "Übertragung nicht verfügbar.",
        "Transfer unavailable.",
        "Transfert indisponible.",
        "Transferencia no disponible.",
        "Overdracht niet beschikbaar.",
        "Передача недоступна.",
        "无法传输。");
    internal static string CancelledTransfer => Pick(
        "Übertragung abgebrochen.",
        "Transfer cancelled.",
        "Transfert annulé.",
        "Transferencia cancelada.",
        "Overdracht geannuleerd.",
        "Передача отменена.",
        "传输已取消。");
    internal static string InUse => Pick(
        "Temporäre Datei noch in Benutzung: ",
        "Temporary file still in use: ",
        "Fichier temporaire encore utilisé : ",
        "Archivo temporal aún en uso: ",
        "Tijdelijk bestand nog in gebruik: ",
        "Временный файл ещё занят: ",
        "临时文件仍在使用中： ");
    internal static string TempCleanup => Pick(
        "Temporäre Datei konnte nicht entfernt werden: ",
        "Could not remove temporary file: ",
        "Impossible de supprimer le fichier temporaire : ",
        "No se pudo borrar el archivo temporal: ",
        "Tijdelijk bestand niet verwijderd: ",
        "Не удалось удалить временный файл: ",
        "无法删除临时文件： ");
    internal static string LocalFiles => Pick(
        "Bitte lokale Dateien oder Ordner auswählen.",
        "Select local files or folders.",
        "Sélectionnez des fichiers ou dossiers locaux.",
        "Elige archivos o carpetas locales.",
        "Kies lokale bestanden of mappen.",
        "Выберите локальные файлы или папки.",
        "请选择本地文件或文件夹。");
    internal static string RestoreFirst => Pick(
        "Bitte zuerst aus dem N30N-Papierkorb zurückholen.",
        "Restore from N30N trash first.",
        "Restaurez d’abord depuis la corbeille N30N.",
        "Primero restaura desde la papelera de N30N.",
        "Herstel eerst vanuit de N30N-prullenbak.",
        "Сначала восстановите из корзины N30N.",
        "请先从 N30N 回收站还原。");
    internal static string NoFiles => Pick(
        "Keine Dateien ausgewählt.",
        "No files selected.",
        "Aucun fichier sélectionné.",
        "No hay archivos seleccionados.",
        "Geen bestanden geselecteerd.",
        "Файлы не выбраны.",
        "未选择文件。");
    internal static string Limit => Pick(
        "Bitte weniger als 100.000 Einträge pro Durchgang wählen.",
        "Select fewer than 100,000 items at a time.",
        "Sélectionnez moins de 100 000 éléments à la fois.",
        "Selecciona menos de 100.000 elementos por vez.",
        "Kies minder dan 100.000 items per keer.",
        "Выберите менее 100 000 элементов за раз.",
        "每次请选择少于 100,000 项。");
    internal static string Links => Pick(
        "Verknüpfungen oder Cloud-Platzhalter bitte vorher lokal kopieren.",
        "Copy linked or cloud files locally first.",
        "Copiez d’abord les fichiers liés ou en ligne sur le PC.",
        "Copia primero al PC los archivos enlazados o de la nube.",
        "Kopieer gekoppelde of cloudbestanden eerst lokaal.",
        "Сначала скопируйте файлы по ссылкам или из облака на ПК.",
        "请先将链接指向的文件或云文件复制到本地。");
    internal static string UnknownDevice => Pick(
        "Das Gerät meldet sich nicht als Steam Frame.",
        "Device is not reporting as a Steam Frame.",
        "L’appareil ne s’identifie pas comme Steam Frame.",
        "El dispositivo no se identifica como Steam Frame.",
        "Apparaat meldt zich niet als Steam Frame.",
        "Устройство не опознано как Steam Frame.",
        "设备未标识为 Steam Frame。");
    internal static string TooMany => Pick(
        "Der Ordner enthält zu viele Einträge.",
        "Too many items in this folder.",
        "Trop d’éléments dans ce dossier.",
        "Demasiados elementos en esta carpeta.",
        "Te veel items in deze map.",
        "В папке слишком много элементов.",
        "文件夹中的项目过多。");
    internal static string InvalidName => Pick(
        "Ungültiger oder zu langer Name im gewählten Pfad.",
        "Invalid or overly long name in path.",
        "Nom incorrect ou trop long dans le chemin.",
        "Nombre no válido o demasiado largo en la ruta.",
        "Ongeldige of te lange naam in pad.",
        "Недопустимое или слишком длинное имя в пути.",
        "路径中的名称无效或过长。");
    internal static string DeepPath => Pick(
        "Ziel zu tief verschachtelt.",
        "Too many nested folders.",
        "Trop de sous-dossiers imbriqués.",
        "Demasiadas subcarpetas anidadas.",
        "Te veel mapniveaus.",
        "Слишком много уровней вложенности.",
        "目录层级过深。");
    internal static string CannotOpen => Pick(
        "Der Ordner konnte nicht geöffnet werden.",
        "Could not open folder.",
        "Impossible d’ouvrir le dossier.",
        "No se pudo abrir la carpeta.",
        "Kan map niet openen.",
        "Не удалось открыть папку.",
        "无法打开文件夹。");
    internal static string LongTarget => Pick(
        "Zielpfad für das USB-Protokoll zu lang.",
        "Destination path too long for USB.",
        "Chemin de destination trop long pour USB.",
        "Ruta de destino demasiado larga para USB.",
        "Doelpad te lang voor USB.",
        "Слишком длинный путь назначения для USB.",
        "USB 目标路径过长。");
    internal static string SizeChanged => Pick(
        "Dateigröße hat sich geändert. Bitte erneut versuchen.",
        "File size changed. Try again.",
        "Taille modifiée. Réessayez.",
        "El tamaño cambió. Vuelve a intentarlo.",
        "Bestandsgrootte gewijzigd. Probeer opnieuw.",
        "Размер файла изменился. Повторите попытку.",
        "文件大小已更改。请重试。");
    internal static string NoAck => Pick(
        "Keine USB-Bestätigung.",
        "No USB acknowledgement.",
        "Aucune confirmation USB.",
        "Sin confirmación USB.",
        "Geen USB-bevestiging.",
        "Нет подтверждения USB.",
        "未收到 USB 确认。");
    internal static string WriteFailed => Pick(
        "Schreiben fehlgeschlagen. Speicherplatz und Zugriffsrechte prüfen.",
        "Write failed. Check space and permissions.",
        "Écriture impossible. Vérifiez l’espace et les droits.",
        "Error de escritura. Comprueba el espacio y los permisos.",
        "Schrijven mislukt. Controleer ruimte en rechten.",
        "Ошибка записи. Проверьте место и права доступа.",
        "写入失败。请检查存储空间和权限。");
    internal static string NotFolder => Pick(
        "Ordner nicht beschreibbar oder bereits als Datei vorhanden.",
        "Cannot write to folder or a file has this name.",
        "Dossier non accessible en écriture ou fichier de même nom.",
        "Carpeta sin permiso de escritura o hay un archivo con ese nombre.",
        "Map niet schrijfbaar of naam in gebruik door bestand.",
        "Нет прав на запись или уже есть файл с этим именем.",
        "文件夹不可写或已有同名文件。");
    internal static string VerifyFailed => Pick(
        "Dateiprüfung fehlgeschlagen. Zieldatei wurde nicht angelegt.",
        "Verification failed. No destination file created.",
        "Échec de la vérification. Fichier non créé.",
        "Falló la verificación. No se creó el archivo de destino.",
        "Controle mislukt. Geen doelbestand gemaakt.",
        "Проверка не пройдена. Файл не создан.",
        "校验失败。未创建目标文件。");
    internal static string CannotReplace => Pick(
        "Ziel hat sich geändert oder Ersetzen ist nicht möglich: ",
        "Destination changed or cannot be replaced: ",
        "Destination modifiée ou remplacement impossible : ",
        "Destino modificado o no se puede reemplazar: ",
        "Doel gewijzigd of niet te vervangen: ",
        "Файл изменён или замена невозможна: ",
        "目标已更改或无法替换： ");
    internal static string NoWrite => Pick(
        "Ziel nicht beschreibbar. Einen anderen Ordner auswählen.",
        "Cannot write here. Choose another folder.",
        "Écriture impossible ici. Choisissez un autre dossier.",
        "No se puede escribir aquí. Elige otra carpeta.",
        "Schrijven niet mogelijk. Kies een andere map.",
        "Запись невозможна. Выберите другую папку.",
        "此处不可写。请选择其他文件夹。");
    internal static string NameOnly => Pick(
        "Bitte einen einzelnen Namen ohne Pfad angeben.",
        "Enter a name without a path.",
        "Indiquez un nom sans chemin.",
        "Escribe un nombre sin ruta.",
        "Voer een naam zonder pad in.",
        "Введите имя без пути.",
        "只输入名称，不含路径。");
    internal static string VisibleName => Pick(
        "Bitte einen sichtbaren Ordnernamen wählen.",
        "Choose a visible folder name.",
        "Choisissez un nom de dossier non masqué.",
        "Elige un nombre de carpeta no oculto.",
        "Kies een zichtbare mapnaam.",
        "Выберите имя для нескрытой папки.",
        "请选择非隐藏文件夹名称。");
    internal static string NameTaken => Pick(
        "Dieser Name ist bereits belegt.",
        "Name already in use.",
        "Ce nom est déjà pris.",
        "Nombre en uso.",
        "Naam al in gebruik.",
        "Имя уже занято.",
        "名称已被占用。");
    internal static string CreateFailed => Pick(
        "Ordner nicht angelegt. Name belegt oder keine Schreibrechte.",
        "Folder not created. Name taken or access denied.",
        "Création impossible. Nom déjà pris ou accès refusé.",
        "No se creó la carpeta. Nombre en uso o acceso denegado.",
        "Map niet gemaakt. Naam in gebruik of toegang geweigerd.",
        "Папка не создана. Имя занято или нет доступа.",
        "未创建文件夹。名称已占用或没有写入权限。");
    internal static string Changed => Pick(
        "Der Eintrag hat sich geändert. Bitte aktualisieren.",
        "Item changed. Refresh the list.",
        "Élément modifié. Actualisez la liste.",
        "Elemento modificado. Actualiza la lista.",
        "Item gewijzigd. Vernieuw de lijst.",
        "Элемент изменён. Обновите список.",
        "项目已更改。请刷新列表。");
    internal static string Taken => Pick(
        "Ziel bereits belegt: ",
        "Destination already exists: ",
        "La destination existe déjà : ",
        "El destino ya existe: ",
        "Doel bestaat al: ",
        "Уже существует: ",
        "目标已存在： ");
    internal static string InvalidItem => Pick(
        "Ungültiger Eintrag.",
        "Invalid item.",
        "Élément incorrect.",
        "Elemento no válido.",
        "Ongeldig item.",
        "Недопустимый элемент.",
        "项目无效。");
    internal static string MoveFailed => Pick(
        "Eintrag geändert, Ziel belegt oder nicht beschreibbar: ",
        "Item changed, destination taken or not writable: ",
        "Élément modifié, destination occupée ou non accessible en écriture : ",
        "Elemento modificado, destino ocupado o sin permiso de escritura: ",
        "Item gewijzigd, doel bezet of niet schrijfbaar: ",
        "Элемент изменён, путь занят или недоступен для записи: ",
        "项目已更改、目标已被占用或不可写： ");
    internal static string SelectFirst => Pick(
        "Bitte zuerst etwas auswählen.",
        "Select an item first.",
        "Sélectionnez un élément.",
        "Selecciona un elemento primero.",
        "Kies eerst een item.",
        "Сначала выберите элемент.",
        "请先选择项目。");
    internal static string InvalidBin => Pick(
        "Ungültige Ablage.",
        "Invalid storage location.",
        "Emplacement incorrect.",
        "Ubicación no válida.",
        "Ongeldige opslaglocatie.",
        "Недопустимое расположение.",
        "存储位置无效。");
    internal static string BinFailed => Pick(
        "Papierkorb kann nicht angelegt werden.",
        "Cannot create trash folder.",
        "Impossible de créer la corbeille.",
        "No se puede crear la papelera.",
        "Kan prullenbak niet maken.",
        "Не удалось создать корзину.",
        "无法创建回收站。");
    internal static string EmptyBin => Pick(
        "In diesem Ordner ist der N30N-Papierkorb leer.",
        "N30N trash is empty in this folder.",
        "La corbeille N30N de ce dossier est vide.",
        "La papelera de N30N de esta carpeta está vacía.",
        "De N30N-prullenbak in deze map is leeg.",
        "Корзина N30N в этой папке пуста.",
        "此文件夹的 N30N 回收站为空。");
    internal static string UnknownAuth => Pick(
        "Unbekannte USB-Anmeldung.",
        "Unknown USB authentication.",
        "Authentification USB inconnue.",
        "Autenticación USB desconocida.",
        "Onbekende USB-verificatie.",
        "Неизвестный способ авторизации USB.",
        "未知的 USB 身份验证方式。");
    internal static string KeyFormat => Pick(
        "USB-Schlüsselformat nicht unterstützt.",
        "Unsupported USB key format.",
        "Format de clé USB non pris en charge.",
        "Formato de clave USB no compatible.",
        "USB-sleutelformaat niet ondersteund.",
        "Формат ключа USB не поддерживается.",
        "不支持此 USB 密钥格式。");
    internal static string BadReply => Pick(
        "Ungültige USB-Antwort.",
        "Invalid USB response.",
        "Réponse USB incorrecte.",
        "Respuesta USB no válida.",
        "Ongeldig USB-antwoord.",
        "Неверный ответ USB.",
        "USB 响应无效。");
    internal static string BadChecksum => Pick(
        "USB-Prüfsumme fehlerhaft.",
        "USB checksum error.",
        "Erreur de somme de contrôle USB.",
        "Error de suma de comprobación USB.",
        "USB-controlesom onjuist.",
        "Ошибка контрольной суммы USB.",
        "USB 校验和错误。");
    internal static string Trust => Pick(
        "USB-Verbindung in der Brille bestätigen.",
        "Confirm the USB connection in the headset.",
        "Confirmez la connexion USB dans le casque.",
        "Confirma la conexión USB en el visor.",
        "Bevestig de USB-verbinding in de headset.",
        "Подтвердите USB-соединение в шлеме.",
        "请在头显中确认 USB 连接。");
    internal static string NotTrusted => Pick(
        "Keine Freigabe. USB-Verbindung auf der Frame prüfen.",
        "No approval. Check USB on the Frame.",
        "Autorisation manquante. Vérifiez l’USB sur le Frame.",
        "Falta autorización. Revisa el USB en Frame.",
        "Geen toestemming. Controleer USB op de Frame.",
        "Нет разрешения. Проверьте USB на Frame.",
        "尚未授权。请在 Frame 上检查 USB 连接。");
    internal static string LongUSB => Pick(
        "Pfad für USB zu lang.",
        "USB path too long.",
        "Chemin USB trop long.",
        "Ruta USB demasiado larga.",
        "USB-pad te lang.",
        "Слишком длинный путь USB.",
        "USB 路径过长。");
    internal static string Rejected => Pick(
        "Die Frame hat den Datenkanal abgelehnt.",
        "Frame rejected the data channel.",
        "Le Frame a refusé le canal de données.",
        "Frame rechazó el canal de datos.",
        "Frame heeft het datakanaal geweigerd.",
        "Frame отклонил канал данных.",
        "Frame 拒绝了数据通道。");
    internal static string ChannelChanged => Pick(
        "USB-Kanal gewechselt.",
        "USB channel changed.",
        "Canal USB modifié.",
        "Canal USB modificado.",
        "USB-kanaal gewijzigd.",
        "Канал USB изменён.",
        "USB 通道已更改。");
    internal static string LargeReply => Pick(
        "USB-Antwort zu groß.",
        "USB response too large.",
        "Réponse USB trop longue.",
        "Respuesta USB demasiado grande.",
        "USB-antwoord te groot.",
        "Слишком большой ответ USB.",
        "USB 响应过大。");
    internal static string StreamError => Pick(
        "Fehler im USB-Datenstrom.",
        "USB data stream error.",
        "Erreur de flux USB.",
        "Error de flujo de datos USB.",
        "Fout in USB-gegevensstroom.",
        "Ошибка потока данных USB.",
        "USB 数据流错误。");
    internal static string NoADB => Pick(
        "Kein lokales ADB aktiv. SideQuest schließen und USB erneut verbinden.",
        "Local ADB inactive. Close SideQuest and reconnect USB.",
        "ADB local inactif. Fermez SideQuest et rebranchez l’USB.",
        "ADB local inactivo. Cierra SideQuest y vuelve a conectar el USB.",
        "Lokale ADB niet actief. Sluit SideQuest en verbind USB opnieuw.",
        "Локальный ADB не запущен. Закройте SideQuest и переподключите USB.",
        "本地 ADB 未运行。请关闭 SideQuest 并重新连接 USB。");
    internal static string LargeADB => Pick(
        "ADB-Antwort zu groß.",
        "ADB response too large.",
        "Réponse ADB trop longue.",
        "Respuesta ADB demasiado grande.",
        "ADB-antwoord te groot.",
        "Слишком большой ответ ADB.",
        "ADB 响应过大。");
    internal static string NoFrameADB => Pick(
        "Lokales ADB meldet keine verfügbare Frame.",
        "Local ADB found no available Frame.",
        "ADB local ne trouve aucun Frame disponible.",
        "ADB local no encontró ningún Frame disponible.",
        "Lokale ADB vindt geen beschikbare Frame.",
        "Локальный ADB не нашёл доступный Frame.",
        "本地 ADB 未找到可用的 Frame。");
    internal static string Ambiguous => Pick(
        "ADB erkennt keine eindeutige USB-Frame. Kabel und Freigabe prüfen.",
        "ADB cannot identify a single USB Frame. Check cable and approval.",
        "ADB ne détecte pas un seul Frame en USB. Vérifiez le câble et l’autorisation.",
        "ADB no identifica un único Frame por USB. Revisa el cable y la autorización.",
        "ADB herkent geen unieke Frame via USB. Controleer kabel en toestemming.",
        "ADB не может однозначно определить Frame. Проверьте кабель и разрешение.",
        "ADB 无法唯一识别 USB 连接的 Frame。请检查线缆和授权。");
    internal static string BadListing => Pick(
        "Keine gültige Ordnerliste von der Frame erhalten.",
        "Invalid folder list from Frame.",
        "Liste de dossiers incorrecte reçue du Frame.",
        "Lista de carpetas de Frame no válida.",
        "Ongeldige mappenlijst van Frame.",
        "Неверный список папок от Frame.",
        "Frame 返回的文件夹列表无效。");
    internal static string Unexpected => Pick(
        "Unerwarteter Dateieintrag auf der Frame.",
        "Unexpected file entry on Frame.",
        "Entrée de fichier inattendue sur le Frame.",
        "Entrada de archivo inesperada en Frame.",
        "Onverwacht bestand op de Frame.",
        "Неожиданная запись о файле на Frame.",
        "Frame 上存在异常文件条目。");
    internal static string WinName => Pick(
        "Windows kann diesen Namen nicht speichern: ",
        "Windows cannot save this name: ",
        "Windows ne peut pas enregistrer ce nom : ",
        "Windows no puede guardar este nombre: ",
        "Windows kan deze naam niet opslaan: ",
        "Windows не может сохранить это имя: ",
        "Windows 无法保存此名称： ");
    internal static string NoneSelected => Pick(
        "Nichts ausgewählt.",
        "Nothing selected.",
        "Aucune sélection.",
        "Nada seleccionado.",
        "Niets geselecteerd.",
        "Ничего не выбрано.",
        "未选择任何项目。");
    internal static string Conflicting => Pick(
        "Windows kann diese Namen nicht unterscheiden: ",
        "Windows treats these names as identical: ",
        "Windows considère ces noms comme identiques : ",
        "Windows considera idénticos estos nombres: ",
        "Windows ziet deze namen als identiek: ",
        "Windows считает эти имена одинаковыми: ",
        "Windows 无法区分这些名称： ");
    internal static string ExistingFolder => Pick(
        "Einen vorhandenen lokalen PC-Ordner auswählen.",
        "Select an existing local PC folder.",
        "Choisissez un dossier existant sur le PC.",
        "Elige una carpeta local existente en el PC.",
        "Kies een bestaande lokale pc-map.",
        "Выберите существующую локальную папку ПК.",
        "请选择电脑上已有的本地文件夹。");
    internal static string NoRedirect => Pick(
        "Bitte einen lokalen Ordner ohne Umleitung auswählen.",
        "Select a local folder without redirection.",
        "Choisissez un dossier local sans redirection.",
        "Elige una carpeta local sin redirección.",
        "Kies een lokale map zonder omleiding.",
        "Выберите локальную папку без перенаправления.",
        "请选择未重定向的本地文件夹。");
    internal static string TransferInterrupted => Pick(
        "Die Frame hat die Übertragung unterbrochen.",
        "Frame interrupted the transfer.",
        "Le Frame a interrompu le transfert.",
        "Frame interrumpió la transferencia.",
        "Frame heeft de overdracht onderbroken.",
        "Frame прервал передачу.",
        "Frame 中断了传输。");
    internal static string Gone => Pick(
        "Datei nicht mehr verfügbar. Bitte aktualisieren.",
        "File unavailable. Refresh the list.",
        "Fichier indisponible. Actualisez la liste.",
        "Archivo no disponible. Actualiza la lista.",
        "Bestand niet beschikbaar. Vernieuw de lijst.",
        "Файл недоступен. Обновите список.",
        "文件已不可用。请刷新列表。");
    internal static string Mismatch => Pick(
        "Die Frame meldet andere oder fehlerhafte Daten. Bitte aktualisieren.",
        "Frame returned different or invalid data. Refresh the list.",
        "Données modifiées ou incorrectes sur le Frame. Actualisez la liste.",
        "Datos diferentes o no válidos en Frame. Actualiza la lista.",
        "Frame geeft andere of ongeldige gegevens. Vernieuw de lijst.",
        "Frame передал другие или неверные данные. Обновите список.",
        "Frame 返回的数据已更改或无效。请刷新列表。");
    internal static string Incomplete => Pick(
        "Datei unvollständig. Bitte erneut übertragen.",
        "Incomplete file. Transfer again.",
        "Fichier incomplet. Relancez le transfert.",
        "Archivo incompleto. Repite la transferencia.",
        "Bestand onvolledig. Probeer opnieuw.",
        "Файл неполный. Повторите передачу.",
        "文件不完整。请重新传输。");
    internal static string NotKept => Pick(
        "Prüfsumme abweichend. Datei wurde nicht übernommen.",
        "Checksum mismatch. File not saved.",
        "Somme de contrôle incorrecte. Fichier non enregistré.",
        "Suma de comprobación incorrecta. Archivo no guardado.",
        "Controlesom wijkt af. Bestand niet opgeslagen.",
        "Контрольные суммы различаются. Файл не сохранён.",
        "校验和不匹配。文件未保存。");
    internal static string Modified => Pick(
        "Zieldatei wurde inzwischen geändert: ",
        "Destination file has changed: ",
        "Fichier de destination modifié : ",
        "Archivo de destino modificado: ",
        "Doelbestand gewijzigd: ",
        "Целевой файл изменён: ",
        "目标文件已更改： ");
    internal static string InUseFrame => Pick(
        "N30N USB ist bereits mit der Frame beschäftigt.",
        "N30N USB is already using the Frame.",
        "N30N USB utilise déjà le Frame.",
        "N30N USB ya usa Frame.",
        "N30N USB gebruikt de Frame al.",
        "N30N USB уже работает с Frame.",
        "N30N USB 正在使用 Frame。");
    internal static string USBChanged => Pick(
        "USB-Verbindung hat sich geändert.",
        "USB connection changed.",
        "Connexion USB modifiée.",
        "Conexión USB modificada.",
        "USB-verbinding gewijzigd.",
        "USB-соединение изменилось.",
        "USB 连接已更改。");
    internal static string Name => Pick(
        "Name",
        "Name",
        "Nom",
        "Nombre",
        "Naam",
        "Имя",
        "名称");
    internal static string Size => Pick(
        "Größe",
        "Size",
        "Taille",
        "Tamaño",
        "Grootte",
        "Размер",
        "大小");
    internal static string Folder => Pick(
        "Ordner",
        "Folder",
        "Dossier",
        "Carpeta",
        "Map",
        "Папка",
        "文件夹");
    internal static string OpenBrowser => Pick(
        "Bitte n30n-gaming.de im Browser öffnen.",
        "Open n30n-gaming.de in your browser.",
        "Ouvrez n30n-gaming.de dans votre navigateur.",
        "Abre n30n-gaming.de en tu navegador.",
        "Open n30n-gaming.de in je browser.",
        "Откройте n30n-gaming.de в браузере.",
        "请在浏览器中打开 n30n-gaming.de。");
    internal static string Title => Pick(
        "N30N USB für Steam Frame   ·   Dateitransfer",
        "N30N USB for Steam Frame   ·   File transfer",
        "N30N USB pour Steam Frame   ·   Transfert de fichiers",
        "N30N USB para Steam Frame   ·   Transferencia de archivos",
        "N30N USB voor Steam Frame   ·   Bestandsoverdracht",
        "N30N USB для Steam Frame   ·   Передача файлов",
        "N30N USB 适用于 Steam Frame   ·   文件传输");
    internal static string Enable => Pick(
        "Entwicklermodus einschalten und USB-Datenkabel anschließen.",
        "Enable developer mode and connect a USB data cable.",
        "Activez le mode développeur et branchez un câble USB de données.",
        "Activa el modo desarrollador y conecta un cable USB de datos.",
        "Schakel de ontwikkelaarsmodus in en sluit een USB-datakabel aan.",
        "Включите режим разработчика и подключите USB-кабель для передачи данных.",
        "请开启开发者模式，并连接 USB 数据线。");
    internal static string Connect => Pick(
        "Verbinden",
        "Connect",
        "Connecter",
        "Conectar",
        "Verbinden",
        "Подключить",
        "连接");
    internal static string UseADB => Pick(
        "ADB nutzen",
        "Use ADB",
        "Utiliser ADB",
        "Usar ADB",
        "ADB gebruiken",
        "Через ADB",
        "使用 ADB");
    internal static string Up => Pick(
        "Ebene hoch",
        "Up one level",
        "Remonter",
        "Subir nivel",
        "Map omhoog",
        "Вверх",
        "上一级");
    internal static string PCFolder => Pick(
        "PC-Ordner …",
        "PC folder …",
        "Dossier PC …",
        "Carpeta PC …",
        "Pc-map …",
        "Папка ПК …",
        "电脑文件夹…");
    internal static string Home => Pick(
        "Home",
        "Home",
        "Accueil",
        "Inicio",
        "Thuis",
        "Домой",
        "主目录");
    internal static string FilesPC => Pick(
        "Dateien auf dem PC",
        "Files on PC",
        "Fichiers du PC",
        "Archivos del PC",
        "Bestanden op pc",
        "Файлы на ПК",
        "电脑上的文件");
    internal static string FilesFrame => Pick(
        "Dateien auf der Frame",
        "Files on Frame",
        "Fichiers du Frame",
        "Archivos de Frame",
        "Bestanden op Frame",
        "Файлы на Frame",
        "Frame 上的文件");
    internal static string Empty => Pick(
        "Ordner ist leer",
        "Folder is empty",
        "Dossier vide",
        "Carpeta vacía",
        "Map is leeg",
        "Папка пуста",
        "文件夹为空");
    internal static string PickFiles => Pick(
        "Dateien wählen …",
        "Select files …",
        "Choisir des fichiers …",
        "Elegir archivos …",
        "Bestanden kiezen …",
        "Выбрать файлы …",
        "选择文件…");
    internal static string SendFolder => Pick(
        "Ordner senden …",
        "Send folder …",
        "Envoyer un dossier …",
        "Enviar carpeta …",
        "Map versturen …",
        "Отправить папку …",
        "发送文件夹…");
    internal static string Report => Pick(
        "Bericht",
        "Report",
        "Rapport",
        "Informe",
        "Verslag",
        "Отчёт",
        "报告");
    internal static string Help => Pick(
        "Hilfe & Lizenzen",
        "Help & licenses",
        "Aide et licences",
        "Ayuda y licencias",
        "Hulp en licenties",
        "Справка и лицензии",
        "帮助与许可");
    internal static string Tip => Pick(
        "Zum Kopieren in die andere Liste oder in den Explorer ziehen.",
        "Drag to the other list or to Explorer to copy.",
        "Glissez vers l’autre liste ou l’Explorateur pour copier.",
        "Arrastra a la otra lista o al Explorador para copiar.",
        "Sleep naar de andere lijst of Verkenner om te kopiëren.",
        "Для копирования перетащите в другой список или Проводник.",
        "拖到另一侧列表或资源管理器即可复制。");
    internal static string Lead => Pick(
        "VR-Preise vergleichen und unsere Guides entdecken auf ",
        "Compare VR prices and explore our guides at ",
        "Comparez les prix VR et consultez nos guides sur ",
        "Compara precios de RV y descubre nuestras guías en ",
        "Vergelijk VR-prijzen en bekijk onze gidsen op ",
        "Сравните цены на VR и читайте руководства на ",
        "比较 VR 价格并查看指南，请访问 ");
    internal static string SiteName => Pick(
        "N30N Gaming im Standardbrowser öffnen",
        "Open N30N Gaming in the default browser",
        "Ouvrir N30N Gaming dans le navigateur par défaut",
        "Abrir N30N Gaming en el navegador predeterminado",
        "N30N Gaming in de standaardbrowser openen",
        "Открыть N30N Gaming в браузере по умолчанию",
        "在默认浏览器中打开 N30N Gaming");
    internal static string Open => Pick(
        "Im Browser öffnen   ·   ",
        "Open in browser   ·   ",
        "Ouvrir dans le navigateur   ·   ",
        "Abrir en el navegador   ·   ",
        "Openen in browser   ·   ",
        "Открыть в браузере   ·   ",
        "在浏览器中打开   ·   ");
    internal static string Disconnected => Pick(
        "Getrennt",
        "Disconnected",
        "Déconnecté",
        "Desconectado",
        "Verbinding verbroken",
        "Отключено",
        "已断开连接");
    internal static string ReconnectHint => Pick(
        "Zum erneuten Verbinden auf „Verbinden“ klicken.",
        "Click Connect to reconnect.",
        "Cliquez sur Connecter pour rétablir la connexion.",
        "Pulsa Conectar para volver a conectar.",
        "Klik op Verbinden om opnieuw te verbinden.",
        "Для повторного подключения нажмите «Подключить».",
        "点击“连接”即可重新连接。");
    internal static string ADBQuestion => Pick(
        "USB ist belegt. Den laufenden lokalen ADB-Dienst verwenden? Nur bei einem vertrauten Programm wie SideQuest zustimmen.",
        "USB is busy. Use the running local ADB service? Only agree if you trust the program, such as SideQuest.",
        "USB occupé. Utiliser le service ADB local en cours ? Acceptez uniquement si vous faites confiance au programme, par exemple SideQuest.",
        "USB ocupado. ¿Usar el servicio ADB local activo? Acepta solo si confías en el programa, como SideQuest.",
        "USB is bezet. Actieve lokale ADB-service gebruiken? Sta dit alleen toe als je het programma vertrouwt, zoals SideQuest.",
        "USB занят. Использовать запущенную локальную службу ADB? Соглашайтесь, только если доверяете программе, например SideQuest.",
        "USB 正忙。是否使用正在运行的本地 ADB 服务？请仅在信任该程序（例如 SideQuest）时同意。");
    internal static string LocalADB => Pick(
        "Lokales ADB verwenden",
        "Use local ADB",
        "Utiliser ADB local",
        "Usar ADB local",
        "Lokale ADB gebruiken",
        "Использовать локальный ADB",
        "使用本地 ADB");
    internal static string TransferReport => Pick(
        "Übertragungsbericht",
        "Transfer report",
        "Rapport de transfert",
        "Informe de transferencia",
        "Overdrachtsverslag",
        "Отчёт о передаче",
        "传输报告");
    internal static string Stopping => Pick(
        "Abbruch läuft …",
        "Cancelling …",
        "Annulation …",
        "Cancelando …",
        "Annuleren …",
        "Отмена …",
        "正在取消…");
    internal static string Wait => Pick(
        "Bitte warten, bis der laufende Vorgang beendet ist.",
        "Wait for the current operation to finish.",
        "Attendez la fin de l’opération.",
        "Espera a que termine la operación.",
        "Wacht tot de bewerking is voltooid.",
        "Дождитесь завершения операции.",
        "请等待当前操作完成。");
    internal static string Offline => Pick(
        "Keine aktive Verbindung.",
        "No active connection.",
        "Aucune connexion active.",
        "Sin conexión activa.",
        "Geen actieve verbinding.",
        "Нет активного подключения.",
        "当前没有连接。");
    internal static string Scanning => Pick(
        "Explorer   ·   Ordner werden eingelesen …",
        "Explorer   ·   Reading folders …",
        "Explorateur   ·   Lecture des dossiers …",
        "Explorador   ·   Leyendo carpetas …",
        "Verkenner   ·   Mappen lezen …",
        "Проводник   ·   Чтение папок …",
        "资源管理器   ·   正在读取文件夹…");
    internal static string Checking => Pick(
        "Prüfe  ",
        "Verifying  ",
        "Vérification  ",
        "Verificando  ",
        "Controleren  ",
        "Проверка  ",
        "正在校验  ");
    internal static string Explorer => Pick(
        "Explorer   ·   ",
        "Explorer   ·   ",
        "Explorateur   ·   ",
        "Explorador   ·   ",
        "Verkenner   ·   ",
        "Проводник   ·   ",
        "资源管理器   ·   ");
    internal static string Of => Pick(
        " von ",
        " of ",
        " sur ",
        " de ",
        " van ",
        " из ",
        " / ");
    internal static string ExplorerError => Pick(
        "Übertragung zum Explorer wurde unterbrochen.",
        "Transfer to Explorer interrupted.",
        "Transfert vers l’Explorateur interrompu.",
        "Transferencia al Explorador interrumpida.",
        "Overdracht naar Verkenner onderbroken.",
        "Передача в Проводник прервана.",
        "传输到资源管理器时中断。");
    internal static string HandedOff => Pick(
        "An den Explorer übergeben. Windows verwaltet den Zielordner.",
        "Sent to Explorer. Windows handles the destination folder.",
        "Transmis à l’Explorateur. Windows gère le dossier de destination.",
        "Enviado al Explorador. Windows gestiona la carpeta de destino.",
        "Naar Verkenner gestuurd. Windows beheert de doelmap.",
        "Передано в Проводник. Папкой назначения управляет Windows.",
        "已交给资源管理器。目标文件夹由 Windows 管理。");
    internal static string CheckDestination => Pick(
        "Explorer-Übertragung beendet. Ziel bitte überprüfen.",
        "Explorer transfer ended. Check the destination.",
        "Transfert terminé. Vérifiez la destination dans l’Explorateur.",
        "Transferencia finalizada. Revisa el destino en el Explorador.",
        "Overdracht beëindigd. Controleer het doel in Verkenner.",
        "Передача завершена. Проверьте результат в Проводнике.",
        "资源管理器传输已结束。请检查目标位置。");
    internal static string PCUnavailable => Pick(
        "PC-Ordner nicht verfügbar. ",
        "PC folder unavailable. ",
        "Dossier PC inaccessible. ",
        "Carpeta del PC no disponible. ",
        "Pc-map niet beschikbaar. ",
        "Папка ПК недоступна. ",
        "电脑文件夹不可用。 ");
    internal static string OpenRight => Pick(
        "Rechts geöffnet: ",
        "Open on the right: ",
        "Ouvert à droite : ",
        "Abierta a la derecha: ",
        "Rechts geopend: ",
        "Справа открыто: ",
        "右侧已打开： ");
    internal static string NavigationError => Pick(
        "Ordnerwechsel unterbrochen.",
        "Folder change interrupted.",
        "Changement de dossier interrompu.",
        "Cambio de carpeta interrumpido.",
        "Wisselen van map onderbroken.",
        "Смена папки прервана.",
        "切换文件夹时中断。");
    internal static string Close => Pick(
        "Schließen",
        "Close",
        "Fermer",
        "Cerrar",
        "Sluiten",
        "Закрыть",
        "关闭");
    internal static string SendTo => Pick(
        "PC-Ordner senden an ",
        "Send PC folder to ",
        "Envoyer le dossier du PC vers ",
        "Enviar carpeta del PC a ",
        "Pc-map versturen naar ",
        "Отправить папку с ПК в ",
        "将电脑文件夹发送到 ");
    internal static string OpenPC => Pick(
        "PC-Ordner öffnen",
        "Open PC folder",
        "Ouvrir un dossier du PC",
        "Abrir carpeta del PC",
        "Pc-map openen",
        "Открыть папку ПК",
        "打开电脑文件夹");
    internal static string Send => Pick(
        "Ordner senden",
        "Send folder",
        "Envoyer le dossier",
        "Enviar carpeta",
        "Map versturen",
        "Отправить папку",
        "发送文件夹");
    internal static string SelectFolder => Pick(
        "Ordner auswählen",
        "Select folder",
        "Choisir le dossier",
        "Elegir carpeta",
        "Map kiezen",
        "Выбрать папку",
        "选择文件夹");
    internal static string ReviewTarget => Pick(
        "Verbindung geändert. Bitte das Ziel prüfen und neu auswählen.",
        "Connection changed. Check and select the destination again.",
        "Connexion modifiée. Vérifiez et sélectionnez à nouveau la destination.",
        "La conexión cambió. Comprueba y selecciona de nuevo el destino.",
        "Verbinding gewijzigd. Controleer en kies het doel opnieuw.",
        "Подключение изменилось. Проверьте и заново выберите папку.",
        "连接已更改。请检查并重新选择目标位置。");
    internal static string PickerFailed => Pick(
        "Ordnerauswahl fehlgeschlagen. ",
        "Could not select folder. ",
        "Échec de la sélection du dossier. ",
        "No se pudo elegir la carpeta. ",
        "Map kiezen mislukt. ",
        "Не удалось выбрать папку. ",
        "无法选择文件夹。 ");
    internal static string SendFilesTo => Pick(
        "Dateien senden an ",
        "Send files to ",
        "Envoyer les fichiers vers ",
        "Enviar archivos a ",
        "Bestanden versturen naar ",
        "Отправить файлы в ",
        "发送文件到 ");
    internal static string Disconnect => Pick(
        "Trennen",
        "Disconnect",
        "Déconnecter",
        "Desconectar",
        "Verbreken",
        "Отключить",
        "断开");
    internal static string NotConnected => Pick(
        "Noch nicht verbunden",
        "Not connected",
        "Non connecté",
        "Sin conexión",
        "Niet verbonden",
        "Нет подключения",
        "未连接");
    internal static string Placeholder => Pick(
        "Hier erscheint die Ordnerstruktur,\nsobald die Frame verbunden ist.",
        "Your folders appear here\nwhen the Frame is connected.",
        "Vos dossiers s’afficheront ici\nune fois le Frame connecté.",
        "Las carpetas aparecerán aquí\nal conectar Frame.",
        "Hier zie je de mappen\nzodra de Frame is verbonden.",
        "После подключения Frame\nздесь появятся папки.",
        "连接 Frame 后，\n此处将显示文件夹。");
    internal static string DropHere => Pick(
        "Dieser Ordner ist leer.\nDateien vom PC hier ablegen.",
        "This folder is empty.\nDrop files from your PC here.",
        "Ce dossier est vide.\nDéposez ici les fichiers du PC.",
        "Esta carpeta está vacía.\nSuelta aquí archivos del PC.",
        "Deze map is leeg.\nSleep hier bestanden van de pc naartoe.",
        "Эта папка пуста.\nПеретащите сюда файлы с ПК.",
        "文件夹为空。\n请将电脑上的文件拖到此处。");
    internal static string CheckConnection => Pick(
        "Verbindung prüfen",
        "Check connection",
        "Vérifiez la connexion",
        "Revisa la conexión",
        "Controleer verbinding",
        "Проверьте подключение",
        "请检查连接");
    internal static string Retry => Pick(
        " Bitte neu verbinden.",
        " Please reconnect.",
        " Reconnectez-vous.",
        " Vuelve a conectar.",
        " Verbind opnieuw.",
        " Подключитесь снова.",
        " 请重新连接。");
    internal static string Interrupted => Pick(
        "USB kurz unterbrochen",
        "USB interrupted",
        "USB interrompu",
        "USB interrumpido",
        "USB onderbroken",
        "Сбой USB",
        "USB 连接中断");
    internal static string RetryIn => Pick(
        "Neuer Versuch in ",
        "Retrying in ",
        "Nouvel essai dans ",
        "Nuevo intento en ",
        "Nieuwe poging over ",
        "Новая попытка через ",
        "重试倒计时 ");
    internal static string Missing => Pick(
        "Windows erkennt die Frame nicht",
        "Windows can’t find Frame",
        "Frame non détecté",
        "Windows no detecta Frame",
        "Windows ziet geen Frame",
        "Windows не видит Frame",
        "Windows 未检测到 Frame");
    internal static string Waiting => Pick(
        "Warte auf die Frame",
        "Waiting for Frame",
        "En attente du Frame",
        "Esperando a Frame",
        "Wachten op Frame",
        "Ожидание Frame",
        "正在等待 Frame");
    internal static string Searching => Pick(
        "Suche läuft. Frame aufwecken, bei Bedarf USB neu verbinden.",
        "Searching. Wake the Frame and reconnect USB if needed.",
        "Recherche en cours. Réveillez le Frame et rebranchez l’USB si nécessaire.",
        "Buscando. Activa Frame y vuelve a conectar el USB si hace falta.",
        "Bezig met zoeken. Wek de Frame en verbind USB zo nodig opnieuw.",
        "Идёт поиск. Разбудите Frame и при необходимости переподключите USB.",
        "正在搜索。请唤醒 Frame，必要时重新连接 USB。");
    internal static string CheckUSB => Pick(
        "USB prüfen",
        "Check USB",
        "Vérifiez l’USB",
        "Revisa el USB",
        "Controleer USB",
        "Проверьте USB",
        "请检查 USB");
    internal static string Connecting => Pick(
        "Verbindung wird geprüft …",
        "Checking connection …",
        "Vérification …",
        "Comprobando …",
        "Verbinding controleren …",
        "Проверка связи …",
        "正在检查连接…");
    internal static string StayAwake => Pick(
        "Die Frame bitte wach halten.",
        "Keep the Frame awake.",
        "Gardez le Frame allumé et actif.",
        "Mantén Frame activo.",
        "Houd de Frame wakker.",
        "Не давайте Frame перейти в спящий режим.",
        "请让 Frame 保持唤醒状态。");
    internal static string Approval => Pick(
        "Freigabe erforderlich",
        "Approval needed",
        "Autorisation requise",
        "Autoriza la conexión",
        "Toestemming nodig",
        "Нужно разрешение",
        "需要授权");
    internal static string Connected => Pick(
        "Frame verbunden",
        "Frame connected",
        "Frame connecté",
        "Frame conectado",
        "Frame verbonden",
        "Frame подключён",
        "Frame 已连接");
    internal static string ViaADB => Pick(
        "USB über lokalen ADB-Dienst",
        "USB via local ADB service",
        "USB via le service ADB local",
        "USB mediante ADB local",
        "USB via lokale ADB-service",
        "USB через локальный ADB",
        "通过本地 ADB 服务连接 USB");
    internal static string Direct => Pick(
        "USB direkt  ·  Kopieren in beide Richtungen",
        "Direct USB  ·  Copy both ways",
        "USB direct  ·  Copie dans les deux sens",
        "USB directo  ·  Copia en ambos sentidos",
        "Directe USB  ·  Beide richtingen",
        "USB напрямую  ·  Копирование в обе стороны",
        "USB 直连  ·  双向复制");
    internal static string Busy => Pick(
        "USB belegt",
        "USB busy",
        "USB occupé",
        "USB ocupado",
        "USB bezet",
        "USB занят",
        "USB 正忙");
    internal static string Preparing => Pick(
        "Dateiliste wird vorbereitet …",
        "Preparing file list …",
        "Préparation de la liste …",
        "Preparando lista de archivos …",
        "Bestandslijst voorbereiden …",
        "Подготовка списка файлов …",
        "正在准备文件列表…");
    internal static string ToPC => Pick(
        "Zum PC   ·   ",
        "To PC   ·   ",
        "Vers le PC   ·   ",
        "Al PC   ·   ",
        "Naar pc   ·   ",
        "На ПК   ·   ",
        "到电脑   ·   ");
    internal static string ToFrame => Pick(
        "Zur Frame   ·   ",
        "To Frame   ·   ",
        "Vers le Frame   ·   ",
        "A Frame   ·   ",
        "Naar Frame   ·   ",
        "На Frame   ·   ",
        "到 Frame   ·   ");
    internal static string OnPC => Pick(
        "Auf dem PC",
        "On PC",
        "Sur le PC",
        "En el PC",
        "Op de pc",
        "На ПК",
        "电脑上");
    internal static string OnFrame => Pick(
        "Auf der Frame",
        "On Frame",
        "Sur le Frame",
        "En Frame",
        "Op de Frame",
        "На Frame",
        "Frame 上");
    internal static string Verified => Pick(
        " geprüft   ·   ",
        " verified   ·   ",
        " vérifié(s)   ·   ",
        " verificados   ·   ",
        " gecontroleerd   ·   ",
        " проверено   ·   ",
        " 项已校验   ·   ");
    internal static string Replaced => Pick(
        " ersetzt   ·   ",
        " replaced   ·   ",
        " remplacé(s)   ·   ",
        " reemplazados   ·   ",
        " vervangen   ·   ",
        " заменено   ·   ",
        " 项已替换   ·   ");
    internal static string Skipped => Pick(
        " übersprungen   ·   ",
        " skipped   ·   ",
        " ignoré(s)   ·   ",
        " omitidos   ·   ",
        " overgeslagen   ·   ",
        " пропущено   ·   ",
        " 项已跳过   ·   ");
    internal static string Folders => Pick(
        " Ordner",
        " folder(s)",
        " dossier(s)",
        " carpetas",
        " mappen",
        " папок",
        " 个文件夹");
    internal static string Cancelled => Pick(
        "Abgebrochen",
        "Cancelled",
        "Annulé",
        "Cancelado",
        "Geannuleerd",
        "Отменено",
        "已取消");
    internal static string SeeReport => Pick(
        " geprüft. Details im Bericht.",
        " verified. See report.",
        " vérifié(s). Consultez le rapport.",
        " verificados. Consulta el informe.",
        " gecontroleerd. Zie verslag.",
        " проверено. См. отчёт.",
        " 项已校验。详见报告。");
    internal static string Reload => Pick(
        "Der Zielordner der Frame wird neu eingelesen.",
        "The Frame destination folder will be reloaded.",
        "Le dossier cible du Frame sera relu.",
        "Se volverá a leer la carpeta de destino de Frame.",
        "De doelmap op de Frame wordt opnieuw gelezen.",
        "Папка назначения на Frame будет перечитана.",
        "将重新读取 Frame 目标文件夹。");
    internal static string Total => Pick(
        "\n\nGeprüfte Dateien: ",
        "\n\nFiles verified: ",
        "\n\nFichiers vérifiés : ",
        "\n\nArchivos verificados: ",
        "\n\nGecontroleerde bestanden: ",
        "\n\nПроверено файлов: ",
        "\n\n已校验文件： ");
    internal static string TotalReplaced => Pick(
        "\nErsetzt: ",
        "\nReplaced: ",
        "\nRemplacés : ",
        "\nReemplazados: ",
        "\nVervangen: ",
        "\nЗаменено: ",
        "\n已替换： ");
    internal static string TotalSkipped => Pick(
        "\nÜbersprungen: ",
        "\nSkipped: ",
        "\nIgnorés : ",
        "\nOmitidos: ",
        "\nOvergeslagen: ",
        "\nПропущено: ",
        "\n已跳过： ");
    internal static string ReadUSB => Pick(
        "USB-Geräte konnten nicht gelesen werden.",
        "Cannot read USB devices.",
        "Lecture des périphériques USB impossible.",
        "No se pudieron leer los dispositivos USB.",
        "Kan USB-apparaten niet lezen.",
        "Не удалось прочитать список USB-устройств.",
        "无法读取 USB 设备。");
    internal static string OneDevice => Pick(
        "Bitte nur eine Steam Frame anschließen.",
        "Connect only one Steam Frame.",
        "Ne connectez qu’un Steam Frame.",
        "Conecta un solo Steam Frame.",
        "Sluit maar één Steam Frame aan.",
        "Подключите только один Steam Frame.",
        "请只连接一台 Steam Frame。");
    internal static string CloseSideQuest => Pick(
        "USB belegt. SideQuest schließen oder „ADB nutzen“ wählen.",
        "USB busy. Close SideQuest or choose Use ADB.",
        "USB occupé. Fermez SideQuest ou choisissez Utiliser ADB.",
        "USB ocupado. Cierra SideQuest o elige Usar ADB.",
        "USB bezet. Sluit SideQuest of kies ADB gebruiken.",
        "USB занят. Закройте SideQuest или выберите «Через ADB».",
        "USB 正忙。请关闭 SideQuest 或选择“使用 ADB”。");
    internal static string WinError => Pick(
        "USB-Verbindung unterbrochen (Windows ",
        "USB disconnected (Windows ",
        "USB déconnecté (Windows ",
        "USB desconectado (Windows ",
        "USB verbroken (Windows ",
        "USB отключён (Windows ",
        "USB 连接中断 (Windows ");
    internal static string NoMatch => Pick(
        "Keine passende Frame.",
        "No matching Frame.",
        "Aucun Frame compatible.",
        "No hay ningún Frame compatible.",
        "Geen geschikte Frame.",
        "Подходящий Frame не найден.",
        "没有匹配的 Frame。");
    internal static string Interface => Pick(
        "Unerwartete USB-Schnittstelle.",
        "Unexpected USB interface.",
        "Interface USB inattendue.",
        "Interfaz USB inesperada.",
        "Onverwachte USB-interface.",
        "Неожиданный интерфейс USB.",
        "USB 接口异常。");
    internal static string MissingChannel => Pick(
        "USB-Datenkanal fehlt.",
        "Missing USB data channel.",
        "Canal de données USB absent.",
        "Falta el canal de datos USB.",
        "USB-datakanaal ontbreekt.",
        "Нет канала данных USB.",
        "缺少 USB 数据通道。");
    internal static string WriteIncomplete => Pick(
        "USB-Schreibvorgang unvollständig.",
        "Incomplete USB write.",
        "Écriture USB incomplète.",
        "Escritura USB incompleta.",
        "USB-schrijfactie onvolledig.",
        "Запись по USB не завершена.",
        "USB 写入未完成。");
    internal static string EmptyReply => Pick(
        "Leere USB-Antwort.",
        "Empty USB response.",
        "Réponse USB vide.",
        "Respuesta USB vacía.",
        "Leeg USB-antwoord.",
        "Пустой ответ USB.",
        "USB 响应为空。");
    internal static string LanguageLabel => Pick(
        "Sprache",
        "Language",
        "Langue",
        "Idioma",
        "Taal",
        "Язык",
        "语言");
    internal static string Automatic => Pick(
        "Wie Windows",
        "Match Windows",
        "Comme Windows",
        "Igual que Windows",
        "Zoals Windows",
        "Как в Windows",
        "跟随 Windows");
    internal static string SaveError => Pick(
        "Sprache nur für diese Sitzung geändert. Speichern nicht möglich.",
        "Language changed for this session only. Could not save.",
        "Langue modifiée pour cette session seulement. Enregistrement impossible.",
        "No se pudo guardar. El idioma solo cambia en esta sesión.",
        "Opslaan mislukt. Taal alleen voor deze sessie gewijzigd.",
        "Не удалось сохранить язык. Изменение действует до выхода.",
        "无法保存语言设置。更改仅在本次运行中有效。");
    internal static string Guide => Pick(
        "1. Auf der Frame unter Steam → Einstellungen → System den Entwicklermodus einschalten. USB-Datenkabel hinten am Kopfband mit dem PC verbinden. Frame wach halten.\n2. Wenn die Brille fragt, den eigenen PC bestätigen. Bei „USB belegt“ SideQuest schließen oder das bereits laufende lokale ADB bewusst auswählen.\n3. Links siehst du den PC, rechts die Frame. Die Pfade über den Listen zeigen den geöffneten Ordner. Doppelklick öffnet einen Unterordner. „Ebene hoch“ wechselt zum übergeordneten Ordner.\n4. Eine oder mehrere Dateien oder Ordner markieren und auf die andere Seite ziehen. Alternativ die jeweilige Kopierschaltfläche verwenden. Innerhalb der App ist der oben angezeigte Ordner der Gegenseite das Ziel. Mit Strg oder Umschalt kannst du mehrere Einträge markieren.\n5. „Dateien wählen“ und „Ordner senden“ öffnen die Windows-Auswahl und kopieren direkt zur Frame. „PC-Ordner“ legt das Ziel für den Rückweg fest. Du kannst Dateien und Ordner zwischen Explorer und rechter Liste in beide Richtungen ziehen. Auch der Desktop ist ein Ziel. Beim Ablegen außerhalb der App entscheidet Windows über gleichnamige Dateien. Die App prüft die Kopie im temporären PC-Ordner vor der Übergabe an Windows. Auf der Frame werden versteckte Dateien und symbolische Links ausgelassen.\n\n6. Rechtsklick in eine Liste öffnet das Menü. Mit „Neuer Ordner“ legst du hier einen Ordner an. „Löschen“ verschiebt die Auswahl nach Rückfrage in den versteckten .N30N-Papierkorb des aktuellen Ordners. „Zurückholen“ stellt die letzte Löschung dort wieder her. Auch nach einem Neustart. Der Papierkorb belegt weiter Speicherplatz.\n\n7. Bei gleichen Dateinamen kannst du „Ersetzen“, „Überspringen“ oder „Abbrechen“ wählen. „Ersetzen“ tauscht die alte Datei nach erfolgreicher Prüfung aus. Die alte Version kommt dabei nicht in den Papierkorb. Beim Ziehen in den Explorer entscheidet Windows.\n\nInnerhalb der App werden Kopien mit SHA-256 geprüft. Vorhandene Ordner werden ergänzt. Ein Abbruch lässt fertige Kopien bestehen. Nach Kabelverlust kann im Ziel ein versteckter Ordner .n30n-… zurückbleiben. Bei einem Fehler bitte neu verbinden.\n\nDer Transfer läuft lokal ohne SSH, Internet oder Telemetrie. Nur bei Klick auf n30n-gaming.de öffnet sich die Website im Standardbrowser. Bei einer USB-Schlüsselanfrage erzeugt Windows einen Schlüssel im eigenen Benutzerprofil. Vertraue nur deinem eigenen PC. Entwicklermodus bei Nichtgebrauch ausschalten.\n\nKostenlose Nutzung. Details in LIZENZ.txt und KOMPONENTEN.txt neben der EXE. Eigenständiges Projekt von N30N. Keine Verbindung zu Valve oder Google.",
        "1. On the Frame, open Steam → Settings → System and enable developer mode. Use a USB data cable from the back of the head strap to the PC. Keep the headset awake. Only approve your own PC. If USB is busy, close SideQuest or choose a trusted local ADB service.\n\n2. PC on the left, Frame on the right. Double-click a folder to open it. Check the destination path above the other list. Use Ctrl or Shift to select multiple items. Drag across or use the copy buttons. Select files and Send folder copy to the Frame. PC folder sets the return destination.\n\n3. Drag between the Frame and Explorer in either direction, including the desktop. Windows handles name conflicts outside the app. Before handing files to Explorer, the app verifies the temporary copy. Hidden files and symbolic links on the Frame are skipped.\n\n4. Right-click to create folders, delete or restore. Delete moves items to .N30N-Papierkorb in the current folder. Restore recovers the last deletion there, even after restarting. Trash still takes up space. Replace permanently discards the old version after verification. Skip keeps it. Cancel leaves completed copies in place.\n\n5. The app verifies copies with SHA-256 and merges folders. A disconnect may leave a hidden .n30n-… folder. Reconnect if needed. Transfers are local without SSH, internet or telemetry. Only the site link opens your browser. Windows stores any requested USB key in your profile. Turn off developer mode when finished.\n\nFree to use. See LIZENZ.txt and KOMPONENTEN.txt beside the EXE. Independent N30N project, unaffiliated with Valve or Google.",
        "1. Sur le Frame, activez le mode développeur dans Steam → Paramètres → Système. Reliez l’arrière du bandeau au PC avec un câble USB de données. Gardez le casque actif. Autorisez uniquement votre PC. Si l’USB est occupé, fermez SideQuest ou choisissez un service ADB local de confiance.\n\n2. Le PC est à gauche, le Frame à droite. Double-cliquez sur un dossier pour l’ouvrir. Vérifiez le chemin au-dessus de la liste de destination. Sélection multiple avec Ctrl ou Maj. Glissez vers l’autre liste ou utilisez les boutons de copie. Choisir des fichiers et Envoyer un dossier copient vers le Frame. Dossier PC définit la destination du retour.\n\n3. Glissez dans les deux sens entre le Frame et l’Explorateur, bureau compris. Windows gère les conflits de noms hors de l’application. La copie temporaire est vérifiée avant sa remise à l’Explorateur. Les fichiers cachés et liens symboliques du Frame sont ignorés.\n\n4. Un clic droit permet de créer un dossier, de supprimer ou de restaurer. Les éléments supprimés sont déplacés dans .N30N-Papierkorb du dossier actuel. Restaurer annule la dernière suppression à cet endroit, même après redémarrage. La corbeille occupe de l’espace. Remplacer supprime définitivement l’ancienne version après vérification. Ignorer la conserve. Annuler laisse les copies terminées en place.\n\n5. Les copies sont vérifiées par SHA-256 et les dossiers fusionnés. Une coupure peut laisser un dossier caché .n30n-… Reconnectez-vous si nécessaire. Transfert local sans SSH, Internet ni télémétrie. Seul le lien du site ouvre le navigateur. Windows conserve la clé USB demandée dans votre profil. Désactivez ensuite le mode développeur.\n\nUtilisation gratuite. Voir LIZENZ.txt et KOMPONENTEN.txt à côté du fichier EXE. Projet indépendant de N30N, sans affiliation à Valve ou Google.",
        "1. En Frame, activa el modo desarrollador en Steam → Parámetros → Sistema. Conecta la parte trasera de la correa al PC con un cable USB de datos. Mantén el visor activo. Autoriza solo tu PC. Si el USB está ocupado, cierra SideQuest o elige un servicio ADB local de confianza.\n\n2. El PC está a la izquierda y Frame a la derecha. Haz doble clic para abrir una carpeta. Comprueba la ruta sobre la lista de destino. Selecciona varios elementos con Ctrl o Mayús. Arrástralos a la otra lista o usa los botones de copia. Elegir archivos y Enviar carpeta copian a Frame. Carpeta PC define el destino de vuelta.\n\n3. Arrastra en ambas direcciones entre Frame y el Explorador, incluido el escritorio. Windows gestiona los nombres duplicados fuera de la aplicación. La copia temporal se verifica antes de pasarla al Explorador. Se omiten los archivos ocultos y los enlaces simbólicos de Frame.\n\n4. Haz clic derecho para crear carpetas, eliminar o restaurar. Eliminar mueve los elementos a .N30N-Papierkorb en la carpeta actual. Restaurar deshace la última eliminación allí, incluso tras reiniciar. La papelera sigue ocupando espacio. Reemplazar descarta definitivamente la versión anterior tras verificar la copia. Omitir la conserva. Cancelar mantiene las copias terminadas.\n\n5. Se verifican las copias con SHA-256 y se combinan las carpetas. Una desconexión puede dejar una carpeta oculta .n30n-… Vuelve a conectar si es necesario. Transferencia local sin SSH, internet ni telemetría. Solo el enlace web abre el navegador. Windows guarda la clave USB solicitada en tu perfil. Desactiva el modo desarrollador al terminar.\n\nUso gratuito. Consulta LIZENZ.txt y KOMPONENTEN.txt junto al EXE. Proyecto independiente de N30N sin afiliación con Valve ni Google.",
        "1. Schakel op de Frame de ontwikkelaarsmodus in via Steam → Instellingen → Systeem. Sluit de achterkant van de hoofdband met een USB-datakabel aan op je pc. Houd de headset wakker. Geef alleen je eigen pc toestemming. Sluit SideQuest als USB bezet is of kies een vertrouwde lokale ADB-service.\n\n2. De pc staat links, de Frame rechts. Dubbelklik om een map te openen. Controleer het pad boven de doellijst. Selecteer meerdere items met Ctrl of Shift. Sleep naar de andere lijst of gebruik de kopieerknoppen. Bestanden kiezen en Map versturen kopiëren naar de Frame. Pc-map bepaalt het doel voor de terugweg.\n\n3. Sleep in beide richtingen tussen de Frame en Verkenner, ook naar het bureaublad. Windows regelt dubbele namen buiten de app. De tijdelijke kopie wordt gecontroleerd vóór overdracht aan Verkenner. Verborgen bestanden en symbolische koppelingen op de Frame worden overgeslagen.\n\n4. Klik met rechts om mappen te maken, te verwijderen of te herstellen. Verwijderen verplaatst items naar .N30N-Papierkorb in de huidige map. Herstellen maakt de laatste verwijdering daar ongedaan, ook na een herstart. De prullenbak neemt ruimte in. Vervangen wist de oude versie definitief na controle. Overslaan behoudt deze. Annuleren laat voltooide kopieën staan.\n\n5. De app controleert kopieën met SHA-256 en voegt mappen samen. Na een onderbreking kan een verborgen map .n30n-… achterblijven. Verbind zo nodig opnieuw. Lokale overdracht zonder SSH, internet of telemetrie. Alleen de websitelink opent je browser. Windows bewaart een aangevraagde USB-sleutel in je profiel. Schakel daarna de ontwikkelaarsmodus uit.\n\nGratis te gebruiken. Zie LIZENZ.txt en KOMPONENTEN.txt naast de EXE. Onafhankelijk project van N30N, niet verbonden aan Valve of Google.",
        "1. На Frame откройте Steam → Настройки → Система и включите режим разработчика. Подключите разъём сзади оголовья к ПК кабелем USB для передачи данных. Не давайте шлему засыпать. Разрешайте доступ только своему ПК. Если USB занят, закройте SideQuest или выберите доверенную локальную службу ADB.\n\n2. Слева ПК, справа Frame. Двойной щелчок открывает папку. Проверьте путь над списком назначения. Для выбора нескольких элементов используйте Ctrl или Shift. Перетащите их в другой список или нажмите кнопку копирования. «Выбрать файлы» и «Отправить папку» копируют на Frame. «Папка ПК» задаёт папку для обратного копирования.\n\n3. Перетаскивайте файлы между Frame и Проводником в обе стороны, в том числе на рабочий стол. За пределами приложения совпадения имён обрабатывает Windows. Временная копия проверяется до передачи Проводнику. Скрытые файлы и символические ссылки на Frame пропускаются.\n\n4. В контекстном меню можно создать папку, удалить или вернуть элементы. При удалении они попадают в .N30N-Papierkorb текущей папки. «Вернуть» отменяет последнее удаление в ней даже после перезапуска. Корзина занимает место. «Заменить» безвозвратно удаляет старую версию после проверки. «Пропустить» сохраняет её. При отмене готовые копии остаются.\n\n5. Копии проверяются по SHA-256, папки объединяются. После обрыва может остаться скрытая папка .n30n-… При необходимости подключитесь снова. Обмен локальный, без SSH, интернета и телеметрии. Браузер открывается только по ссылке. Windows хранит запрошенный ключ USB в вашем профиле. После работы выключите режим разработчика.\n\nБесплатное использование. См. LIZENZ.txt и KOMPONENTEN.txt рядом с EXE. Независимый проект N30N, не связан с Valve или Google.",
        "1. 在 Frame 上打开 Steam → 设置 → 系统，启用开发者模式。使用 USB 数据线将头带后方的接口连接到电脑。让头显保持唤醒状态。仅授权自己的电脑。若 USB 被占用，请关闭 SideQuest 或选择可信的本地 ADB 服务。\n\n2. 左侧是电脑，右侧是 Frame。双击文件夹即可打开。请确认目标列表上方的路径。按住 Ctrl 或 Shift 可多选。拖到另一侧或使用复制按钮。“选择文件”和“发送文件夹”会复制到 Frame。“电脑文件夹”可设置复制回电脑时的目标位置。\n\n3. 在 Frame 和资源管理器之间可双向拖放，也可拖到桌面。应用外的重名冲突由 Windows 处理。交给资源管理器前，应用会校验临时副本。Frame 上的隐藏文件和符号链接会被跳过。\n\n4. 右键菜单可以新建文件夹、删除或还原。删除会将项目移至当前文件夹中的 .N30N-Papierkorb。“还原”可撤销此处上一次删除，重启后仍有效。回收站仍占用空间。“替换”在校验成功后会永久丢弃旧版本。“跳过”则保留旧版本。“取消”会保留已完成的副本。\n\n5. 应用会使用 SHA-256 校验副本，并合并同名文件夹。连接中断后可能留下 .n30n-… 隐藏文件夹。必要时请重新连接。传输在本地进行，无需 SSH 或互联网，不收集遥测数据。只有点击网站链接才会打开浏览器。若请求 USB 密钥，Windows 会将其保存在用户配置文件中。使用完毕后请关闭开发者模式。\n\n免费使用。详见 EXE 旁的 LIZENZ.txt 和 KOMPONENTEN.txt。N30N 独立项目，与 Valve 或 Google 无关联。");
}
}
