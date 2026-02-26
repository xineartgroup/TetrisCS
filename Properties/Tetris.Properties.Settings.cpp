#include "Tetris.Properties.Settings.h"

namespace Tetris
{
	namespace Properties
	{

Settings *Settings::defaultInstance = (static_cast<Settings*>(System::Configuration::ApplicationSettingsBase::Synchronized(new Settings())));

		const Tetris::Properties::Settings &Settings::getDefault() const
		{
			return defaultInstance;
		}
	}
}
